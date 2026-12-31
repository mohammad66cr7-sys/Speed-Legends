using UnityEngine;

namespace SpeedLegends
{
    public sealed class NitroController : MonoBehaviour
    {
        [SerializeField] private ArcadeVehicleController vehicle;
        [SerializeField, Range(1f, 1.5f)] private float boostMultiplier = 1.28f;
        [SerializeField] private float capacitySeconds = 5f;
        [SerializeField] private float rechargePerSecond = 0.45f;
        [SerializeField] private VehicleInput input;

        public float Energy01 { get; private set; } = 1f;
        public bool IsBoosting { get; private set; }

        private void Update()
        {
            bool canBoost = input != null && input.NitroHeld && Energy01 > 0f;
            IsBoosting = canBoost;
            if (canBoost)
                Energy01 = Mathf.Max(0f, Energy01 - Time.deltaTime / Mathf.Max(0.1f, capacitySeconds));
            else
                Energy01 = Mathf.Min(1f, Energy01 + rechargePerSecond * Time.deltaTime);

            if (vehicle != null)
                vehicle.SetNitroMultiplier(IsBoosting ? boostMultiplier : 1f);
        }
    }
}
