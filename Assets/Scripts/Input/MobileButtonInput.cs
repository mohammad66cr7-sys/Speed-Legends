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
        public void Steer(float value) { if (vehicleInput != null) vehicleInput.SetSteering(value); }
        public void CalibrateTilt() { if (vehicleInput != null) vehicleInput.CalibrateTilt(); }
    }
}
