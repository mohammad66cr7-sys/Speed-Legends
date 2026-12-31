using UnityEngine;

namespace SpeedLegends
{
    public sealed class MobileButtonInput : MonoBehaviour
    {
        [SerializeField] private VehicleInput vehicleInput;

        public void ThrottleDown() { if (vehicleInput != null) vehicleInput.SetThrottle(1f); }
        public void ThrottleUp() { if (vehicleInput != null) vehicleInput.SetThrottle(0f); }
        public void BrakeDown() { if (vehicleInput != null) vehicleInput.SetBrake(1f); }
        public void BrakeUp() { if (vehicleInput != null) vehicleInput.SetBrake(0f); }
        public void NitroDown() { if (vehicleInput != null) vehicleInput.SetNitro(true); }
        public void NitroUp() { if (vehicleInput != null) vehicleInput.SetNitro(false); }
        public void SteerLeftDown() { if (vehicleInput != null) vehicleInput.SetTouchSteering(-1f); }
        public void SteerRightDown() { if (vehicleInput != null) vehicleInput.SetTouchSteering(1f); }
        public void SteerUp() { if (vehicleInput != null) vehicleInput.ClearTouchSteering(); }
        public void ToggleSteeringMode() { if (vehicleInput != null) vehicleInput.SetTiltEnabled(!vehicleInput.TiltEnabled); }
        public void IncreaseSensitivity() { if (vehicleInput != null) vehicleInput.SetSensitivity(vehicleInput.Sensitivity + 0.25f); }
        public void DecreaseSensitivity() { if (vehicleInput != null) vehicleInput.SetSensitivity(vehicleInput.Sensitivity - 0.25f); }
        public void CalibrateTilt() { if (vehicleInput != null) vehicleInput.CalibrateTilt(); }

        private void OnApplicationPause(bool paused)
        {
            if (paused) ReleaseAllControls();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) ReleaseAllControls();
        }

        private void OnDisable()
        {
            ReleaseAllControls();
        }

        private void ReleaseAllControls()
        {
            if (vehicleInput == null) return;
            vehicleInput.SetThrottle(0f);
            vehicleInput.SetBrake(0f);
            vehicleInput.SetNitro(false);
            vehicleInput.ClearTouchSteering();
        }
    }
}
