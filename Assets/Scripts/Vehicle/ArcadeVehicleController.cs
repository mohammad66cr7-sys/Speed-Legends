using UnityEngine;

namespace SpeedLegends
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ArcadeVehicleController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private VehicleInput input;
        [SerializeField] private Transform centerOfMass;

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

        private Rigidbody body;
        private float nitroMultiplier = 1f;
        private float smoothedThrottle;
        private float smoothedBrake;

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
        }

        public void SetNitroMultiplier(float value) => nitroMultiplier = Mathf.Clamp(value, 1f, 1.5f);

        private void FixedUpdate()
        {
            if (input == null || body == null) return;

            float dt = Time.fixedDeltaTime;
            smoothedThrottle = Mathf.MoveTowards(smoothedThrottle, input.Throttle, inputResponse * dt);
            smoothedBrake = Mathf.MoveTowards(smoothedBrake, input.Brake, inputResponse * dt);

            Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
            float forwardKph = localVelocity.z * 3.6f;
            float forwardSpeed = localVelocity.z;

            // Throttle is limited in both directions so the car cannot accelerate endlessly.
            if (smoothedThrottle > 0.001f)
            {
                if (forwardKph >= 0f && forwardKph < maxSpeedKph)
                    body.AddForce(transform.forward * smoothedThrottle * motorForce * nitroMultiplier, ForceMode.Force);
                else if (forwardKph < 0f && forwardKph > -reverseSpeedKph)
                    body.AddForce(transform.forward * smoothedThrottle * motorForce * 0.65f, ForceMode.Force);
            }

            // Brake slows the car first; reverse is engaged only close to a stop.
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
            {
                body.AddForce(-body.velocity * coastDamping, ForceMode.Acceleration);
            }

            float speed01 = Mathf.Clamp01(Mathf.Abs(forwardKph) / Mathf.Max(1f, maxSpeedKph));
            float steerRate = Mathf.Lerp(steeringAtLowSpeed, steeringAtHighSpeed, speed01);
            float direction = forwardKph < -1f ? -1f : 1f;
            if (body.velocity.sqrMagnitude > 0.8f)
            {
                float yaw = input.Steering * steerRate * direction * dt;
                body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));
            }

            // Reduce sideways sliding without abruptly cancelling all lateral motion.
            Vector3 lateralVelocity = transform.right * Vector3.Dot(body.velocity, transform.right);
            body.AddForce(-lateralVelocity * lateralGrip, ForceMode.Acceleration);

            // Keep downforce moderate and only apply it while close to the road surface.
            bool nearGround = Physics.Raycast(transform.position + Vector3.up * 0.35f,
                Vector3.down, 1.8f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (nearGround)
            {
                float speedSquared = body.velocity.sqrMagnitude;
                body.AddForce(-transform.up * (speedSquared * downforce * 0.00012f), ForceMode.Acceleration);
            }

            // Hard safety cap prevents physics impulses or nitro from exceeding the tuned speed.
            Vector3 horizontalVelocity = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
            float maxForwardSpeed = maxSpeedKph / 3.6f * (nitroMultiplier > 1f ? nitroMultiplier : 1f);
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