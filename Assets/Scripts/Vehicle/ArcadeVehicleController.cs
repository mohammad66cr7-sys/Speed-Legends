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
        [SerializeField] private float brakeForce = 14000f;
        [SerializeField] private float maxSpeedKph = 220f;
        [SerializeField] private float reverseSpeedKph = 35f;
        [SerializeField] private float steeringAtLowSpeed = 85f;
        [SerializeField] private float steeringAtHighSpeed = 28f;
        [SerializeField] private float lateralGrip = 5.5f;
        [SerializeField] private float downforce = 35f;

        private Rigidbody body;
        private float nitroMultiplier = 1f;
        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = Mathf.Max(body.mass, 1000f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            if (centerOfMass != null)
                body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
            if (input == null) input = GetComponent<VehicleInput>();
        }

        public void SetNitroMultiplier(float value) => nitroMultiplier = Mathf.Clamp(value, 1f, 1.5f);

        private void FixedUpdate()
        {
            if (input == null) return;

            Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
            float forwardKph = localVelocity.z * 3.6f;
            float throttle = input.Throttle;
            float brake = input.Brake;

            if (forwardKph < -1f) throttle = 0f;
            if (forwardKph > 3f) brake = Mathf.Max(brake, input.Throttle * 0.0f);

            float speedLimit = throttle > 0f ? maxSpeedKph : reverseSpeedKph;
            if (Mathf.Abs(forwardKph) < speedLimit)
            {
                float direction = forwardKph < -1f ? -1f : 1f;
                body.AddForce(transform.forward * (throttle * motorForce * nitroMultiplier * direction), ForceMode.Force);
            }

            if (brake > 0f)
                body.AddForce(-body.velocity.normalized * brake * brakeForce, ForceMode.Force);

            float speed01 = Mathf.Clamp01(Mathf.Abs(forwardKph) / maxSpeedKph);
            float steerAngle = Mathf.Lerp(steeringAtLowSpeed, steeringAtHighSpeed, speed01);
            float steer = input.Steering * steerAngle * Time.fixedDeltaTime;
            if (body.velocity.sqrMagnitude > 1f)
                body.MoveRotation(body.rotation * Quaternion.Euler(0f, steer, 0f));

            Vector3 lateral = transform.right * Vector3.Dot(body.velocity, transform.right);
            body.AddForce(-lateral * lateralGrip, ForceMode.Acceleration);
            body.AddForce(-transform.up * (body.velocity.sqrMagnitude * downforce), ForceMode.Force);
        }
    }
}
