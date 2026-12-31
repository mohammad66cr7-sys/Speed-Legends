using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class VehicleController : MonoBehaviour
{
    [Header("Wheel colliders: front-left, front-right, rear-left, rear-right")]
    [SerializeField] private WheelCollider[] wheels = new WheelCollider[4];
    [SerializeField] private Transform[] wheelMeshes = new Transform[4];
    [Header("Driving")]
    [SerializeField, Min(100f)] private float motorTorque = 1500f;
    [SerializeField, Min(100f)] private float brakeTorque = 3000f;
    [SerializeField, Min(10f)] private float maxSteerAngle = 30f;
    [SerializeField, Min(10f)] private float maxSpeedKph = 190f;
    [SerializeField] private float steeringLerp = 5f;
    [Header("Mobile input")]
    [SerializeField] private bool useTiltSteering = true;
    [SerializeField, Range(0.1f, 4f)] private float tiltSensitivity = 1.5f;
    [SerializeField, Range(0f, 0.4f)] private float tiltDeadZone = 0.08f;
    private Rigidbody body;
    private float throttle;
    private float brake;
    private float mobileThrottle;
    private float mobileBrake;
    private float steer;
    private float steerTarget;
    private float nitroMultiplier = 1f;

    public float SpeedKph => body ? body.velocity.magnitude * 3.6f : 0f;
    public float NormalizedSpeed => Mathf.Clamp01(SpeedKph / maxSpeedKph);

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = Mathf.Max(body.mass, 900f);
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.centerOfMass = new Vector3(0f, -0.45f, 0.05f);
    }

    private void Update()
    {
        float keyboardSteer = Input.GetAxisRaw("Horizontal");
        if (useTiltSteering && SystemInfo.supportsAccelerometer)
        {
            float tilt = Input.acceleration.x;
            steerTarget = Mathf.Abs(tilt) < tiltDeadZone ? 0f : Mathf.Clamp(tilt * tiltSensitivity, -1f, 1f);
        }
        else steerTarget = keyboardSteer;

        steer = Mathf.MoveTowards(steer, steerTarget, steeringLerp * Time.deltaTime);
        throttle = Mathf.Max(mobileThrottle, (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) ? 1f : 0f);
        brake = Mathf.Max(mobileBrake, (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) ? 1f : 0f);
        UpdateWheelVisuals();
    }

    private void FixedUpdate()
    {
        if (wheels == null || wheels.Length < 4) return;
        float speedFactor = Mathf.Lerp(1f, 0.45f, NormalizedSpeed);
        float steerAngle = steer * maxSteerAngle * speedFactor;
        wheels[0].steerAngle = steerAngle;
        wheels[1].steerAngle = steerAngle;
        float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
        float drive = throttle * motorTorque * nitroMultiplier;
        float braking = brake * brakeTorque;
        if (forwardSpeed * 3.6f > maxSpeedKph && drive > 0f) drive = 0f;
        for (int i = 0; i < wheels.Length; i++)
        {
            wheels[i].motorTorque = i >= 2 ? drive : 0f;
            wheels[i].brakeTorque = braking;
        }
    }

    public void SetThrottle(float value) => mobileThrottle = Mathf.Clamp01(value);
    public void SetBrake(float value) => mobileBrake = Mathf.Clamp01(value);
    public void SetSteering(float value) { steerTarget = Mathf.Clamp(value, -1f, 1f); useTiltSteering = false; }
    public void SetTiltEnabled(bool enabled) => useTiltSteering = enabled;
    public void SetNitroActive(bool active) => nitroMultiplier = active ? 1.35f : 1f;
    public void CalibrateTilt() { tiltDeadZone = Mathf.Clamp(Mathf.Abs(Input.acceleration.x) + 0.08f, 0.08f, 0.4f); }

    private void UpdateWheelVisuals()
    {
        if (wheels == null || wheelMeshes == null) return;
        int count = Mathf.Min(wheels.Length, wheelMeshes.Length);
        for (int i = 0; i < count; i++)
            if (wheels[i] && wheelMeshes[i])
            {
                wheels[i].GetWorldPose(out Vector3 pos, out Quaternion rot);
                wheelMeshes[i].SetPositionAndRotation(pos, rot);
            }
    }
}