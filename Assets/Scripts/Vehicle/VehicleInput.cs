using UnityEngine;

namespace SpeedLegends
{
    public sealed class VehicleInput : MonoBehaviour
    {
        [Range(-1f, 1f)] public float Steering { get; private set; }
        [Range(0f, 1f)] public float Throttle { get; private set; }
        [Range(0f, 1f)] public float Brake { get; private set; }
        public bool NitroHeld { get; private set; }

        private float neutralTilt;
        private float sensitivity = 1.5f;
        private bool tiltEnabled = true;

        public void SetSteering(float value) => Steering = Mathf.Clamp(value, -1f, 1f);
        public void SetThrottle(float value) => Throttle = Mathf.Clamp01(value);
        public void SetBrake(float value) => Brake = Mathf.Clamp01(value);
        public void SetNitro(bool value) => NitroHeld = value;

        public void SetSensitivity(float value) => sensitivity = Mathf.Clamp(value, 0.5f, 3f);
        public void SetTiltEnabled(bool value) => tiltEnabled = value;

        public void CalibrateTilt() => neutralTilt = Input.acceleration.x;

        private void Update()
        {
            if (!tiltEnabled) return;
            float tilt = (Input.acceleration.x - neutralTilt) * sensitivity;
            Steering = Mathf.Clamp(tilt, -1f, 1f);
        }
    }
}
