using UnityEngine;

namespace SpeedLegends
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ArcadeVehicleController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private VehicleInput input;
        [SerializeField] private Transform centerOfMass;
        [SerializeField] private WheelCollider[] wheelColliders = new WheelCollider[4];
        [SerializeField] private Transform[] wheelVisuals = new Transform[4];

        [Header("Vehicle tuning")]
        [SerializeField] private float motorForce = 9500f;
        [SerializeField] private float reverseForce = 5000f;
        [SerializeField] private float brakeForce = 14000f;
        [SerializeField] private float maxSpeedKph = 220f;
        [SerializeField] private float reverseSpeedKph = 35f;
        [SerializeField] private float steeringAtLowSpeed = 85f;
        [SerializeField] private float steeringAtHighSpeed = 28f;
        [SerializeField] private float lateralGrip = 5.5f;
        [SerializeField] private float downforce = 35f;
        [SerializeField, Range(1f, 15f)] private float inputResponse = 7f;
        [SerializeField, Range(0f, 1f)] private float coastDamping = 0.08f;
        [SerializeField, Range(15f, 38f)] private float maxWheelSteerAngle = 30f;
        [SerializeField, Min(0f)] private float antiRollStiffness = 6500f;

        private Rigidbody body;
        private float nitroMultiplier = 1f;
        private float smoothedThrottle;
        private float smoothedBrake;
        private bool useWheelColliders;

        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;
        public float ForwardSpeedKph => body == null ? 0f : transform.InverseTransformDirection(body.velocity).z * 3.6f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = Mathf.Max(body.mass, 1000f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.maxAngularVelocity = 2.5f;
            if (centerOfMass != null)
                body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
            else
                body.centerOfMass = new Vector3(0f, -0.28f, 0f);
            if (input == null) input = GetComponent<VehicleInput>();

            useWheelColliders = wheelColliders != null && wheelColliders.Length >= 4;
            if (useWheelColliders)
                for (int i = 0; i < 4; i++)
                    if (wheelColliders[i] == null) useWheelColliders = false;
        }

        public void SetNitroMultiplier(float value) => nitroMultiplier = Mathf.Clamp(value, 1f, 1.5f);

        private void FixedUpdate()
        {
            if (input == null || body == null) return;
            float dt = Time.fixedDeltaTime;
            smoothedThrottle = Mathf.MoveTowards(smoothedThrottle, input.Throttle, inputResponse * dt);
            smoothedBrake = Mathf.MoveTowards(smoothedBrake, input.Brake, inputResponse * dt);

            if (useWheelColliders)
                ApplyWheelPhysics(dt);
            else
                ApplyArcadeFallback(dt);
        }

        private void ApplyWheelPhysics(float dt)
        {
            float speedKph = ForwardSpeedKph;
            float speed01 = Mathf.Clamp01(Mathf.Abs(speedKph) / Mathf.Max(1f, maxSpeedKph));
            float steerAngle = Mathf.Lerp(maxWheelSteerAngle, maxWheelSteerAngle * 0.42f, speed01) * input.Steering;

            wheelColliders[0].steerAngle = steerAngle;
            wheelColliders[1].steerAngle = steerAngle;
            wheelColliders[2].steerAngle = 0f;
            wheelColliders[3].steerAngle = 0f;

            float motorTorque = 0f;
            float brakeTorque = 0f;
            float radius = Mathf.Max(0.2f, wheelColliders[0].radius);
            float torquePerWheel = motorForce * radius * 0.25f;

            if (smoothedThrottle > 0.01f)
            {
                if (speedKph >= 0f && speedKph < maxSpeedKph)
                    motorTorque = torquePerWheel * smoothedThrottle * nitroMultiplier;
                else if (speedKph < 0f)
                    motorTorque = torquePerWheel * smoothedThrottle * 0.55f;
            }

            if (smoothedBrake > 0.01f)
            {
                if (speedKph > 2f)
                    brakeTorque = brakeForce * 0.25f * smoothedBrake;
                else if (speedKph < -2f)
                    brakeTorque = brakeForce * 0.25f * smoothedBrake;
                else if (speedKph > -reverseSpeedKph)
                    motorTorque = -reverseForce * radius * 0.25f * smoothedBrake;
            }

            for (int i = 0; i < 4; i++)
            {
                wheelColliders[i].motorTorque = motorTorque;
                wheelColliders[i].brakeTorque = brakeTorque;
            }

            ApplyAntiRoll(0, 1);
            ApplyAntiRoll(2, 3);
            UpdateWheelVisuals();
            if (body.velocity.sqrMagnitude > 4f)
                body.AddForce(-transform.up * body.velocity.sqrMagnitude * downforce * 0.00008f, ForceMode.Acceleration);
        }

        private void ApplyAntiRoll(int leftIndex, int rightIndex)
        {
            WheelCollider left = wheelColliders[leftIndex];
            WheelCollider right = wheelColliders[rightIndex];
            float leftTravel = GetSuspensionTravel(left);
            float rightTravel = GetSuspensionTravel(right);
            float antiRollForce = (leftTravel - rightTravel) * antiRollStiffness;

            if (left.GetGroundHit(out WheelHit leftHit))
                body.AddForceAtPosition(left.transform.up * -antiRollForce, leftHit.point, ForceMode.Force);
            if (right.GetGroundHit(out WheelHit rightHit))
                body.AddForceAtPosition(right.transform.up * antiRollForce, rightHit.point, ForceMode.Force);
        }

        private static float GetSuspensionTravel(WheelCollider wheel)
        {
            if (!wheel.GetGroundHit(out WheelHit hit)) return 1f;
            float distance = Mathf.Max(0.01f, wheel.suspensionDistance);
            float compression = -wheel.transform.InverseTransformPoint(hit.point).y - wheel.radius;
            return Mathf.Clamp01(1f - compression / distance);
        }

        private void UpdateWheelVisuals()
        {
            if (wheelVisuals == null) return;
            int count = Mathf.Min(4, Mathf.Min(wheelVisuals.Length, wheelColliders.Length));
            for (int i = 0; i < count; i++)
            {
                if (wheelVisuals[i] == null || wheelColliders[i] == null) continue;
                wheelColliders[i].GetWorldPose(out Vector3 position, out Quaternion rotation);
                wheelVisuals[i].position = position;
                wheelVisuals[i].rotation = rotation * Quaternion.Euler(0f, 0f, 90f);
            }
        }

        private void ApplyArcadeFallback(float dt)
        {
            Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
            float forwardKph = localVelocity.z * 3.6f;
            float forwardSpeed = localVelocity.z;

            if (smoothedThrottle > 0.001f)
            {
                if (forwardKph >= 0f && forwardKph < maxSpeedKph)
                    body.AddForce(transform.forward * smoothedThrottle * motorForce * nitroMultiplier, ForceMode.Force);
                else if (forwardKph < 0f && forwardKph > -reverseSpeedKph)
                    body.AddForce(transform.forward * smoothedThrottle * motorForce * 0.65f, ForceMode.Force);
            }

            if (smoothedBrake > 0.001f)
            {
                if (forwardSpeed > 0.7f)
                    body.AddForce(-transform.forward * smoothedBrake * brakeForce, ForceMode.Force);
                else if (forwardSpeed < -0.7f)
                    body.AddForce(transform.forward * smoothedBrake * brakeForce, ForceMode.Force);
                else if (forwardKph > -reverseSpeedKph)
                    body.AddForce(-transform.forward * smoothedBrake * reverseForce, ForceMode.Force);
            }
            else if (smoothedThrottle < 0.01f && body.velocity.sqrMagnitude > 0.2f)
                body.AddForce(-body.velocity * coastDamping, ForceMode.Acceleration);

            float speed01 = Mathf.Clamp01(Mathf.Abs(forwardKph) / Mathf.Max(1f, maxSpeedKph));
            float steerRate = Mathf.Lerp(steeringAtLowSpeed, steeringAtHighSpeed, speed01);
            float direction = forwardKph < -1f ? -1f : 1f;
            if (body.velocity.sqrMagnitude > 0.8f)
                body.MoveRotation(body.rotation * Quaternion.Euler(0f, input.Steering * steerRate * direction * dt, 0f));

            Vector3 lateralVelocity = transform.right * Vector3.Dot(body.velocity, transform.right);
            body.AddForce(-lateralVelocity * lateralGrip, ForceMode.Acceleration);
            bool nearGround = Physics.Raycast(transform.position + Vector3.up * 0.35f,
                Vector3.down, 1.8f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (nearGround)
                body.AddForce(-transform.up * (body.velocity.sqrMagnitude * downforce * 0.00012f), ForceMode.Acceleration);

            Vector3 horizontalVelocity = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
            float maxForwardSpeed = maxSpeedKph / 3.6f * Mathf.Max(1f, nitroMultiplier);
            if (forwardKph > maxSpeedKph * nitroMultiplier && horizontalVelocity.sqrMagnitude > maxForwardSpeed * maxForwardSpeed)
            {
                Vector3 verticalVelocity = Vector3.Project(body.velocity, Vector3.up);
                body.velocity = horizontalVelocity.normalized * maxForwardSpeed + verticalVelocity;
            }
            else if (forwardKph < -reverseSpeedKph)
            {
                Vector3 verticalVelocity = Vector3.Project(body.velocity, Vector3.up);
                Vector3 forwardOnly = Vector3.Project(body.velocity, transform.forward);
                Vector3 lateralOnly = body.velocity - forwardOnly - verticalVelocity;
                body.velocity = -transform.forward * (reverseSpeedKph / 3.6f) + lateralOnly + verticalVelocity;
            }
        }
    }
}