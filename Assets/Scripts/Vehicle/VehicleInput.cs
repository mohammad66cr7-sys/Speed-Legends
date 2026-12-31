using UnityEngine;

namespace SpeedLegends
{
    public sealed class VehicleInput : MonoBehaviour
    {
        [Range(-1f, 1f)] public float Steering { get; private set; }
        [Range(0f, 1f)] public float Throttle { get; private set; }
        [Range(0f, 1f)] public float Brake { get; private set; }
        public bool NitroHeld { get; private set; }
        public bool TiltEnabled => tiltEnabled;
        public float Sensitivity => sensitivity;

        private float neutralTilt;
        [SerializeField, Range(0.5f, 3f)] private float sensitivity = 1.5f;
        [SerializeField] private bool tiltEnabled = true;
        private float touchSteering;
        private bool touchSteeringActive;

        public void SetSteering(float value) => Steering = Mathf.Clamp(value, -1f, 1f);
        public void SetTouchSteering(float value)
        {
            touchSteering = Mathf.Clamp(value, -1f, 1f);
            touchSteeringActive = Mathf.Abs(touchSteering) > 0.01f;
        }
        public void ClearTouchSteering()
        {
            touchSteering = 0f;
            touchSteeringActive = false;
        }
        public void SetThrottle(float value) => Throttle = Mathf.Clamp01(value);
        public void SetBrake(float value) => Brake = Mathf.Clamp01(value);
        public void SetNitro(bool value) => NitroHeld = value;
        public void SetSensitivity(float value) => sensitivity = Mathf.Clamp(value, 0.5f, 3f);
        public void SetTiltEnabled(bool value)
        {
            tiltEnabled = value;
            ClearTouchSteering();
            if (tiltEnabled) CalibrateTilt();
            else Steering = 0f;
        }
        public void CalibrateTilt() => neutralTilt = Input.acceleration.x;

        private void Update()
        {
            if (touchSteeringActive)
            {
                Steering = touchSteering;
                return;
            }
            if (!tiltEnabled)
            {
                Steering = 0f;
                return;
            }
            float tilt = (Input.acceleration.x - neutralTilt) * sensitivity;
            Steering = Mathf.Clamp(tilt, -1f, 1f);
        }
    }
}