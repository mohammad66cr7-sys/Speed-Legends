using UnityEngine;

namespace SpeedLegends
{
    public sealed class NitroController : MonoBehaviour
    {
        [SerializeField] private ArcadeVehicleController vehicle;
        [SerializeField, Range(1f, 1.5f)] private float boostMultiplier = 1.28f;
        [SerializeField, Min(0.1f)] private float capacitySeconds = 5f;
        [SerializeField, Min(0f)] private float rechargePerSecond = 0.45f;
        [SerializeField] private VehicleInput input;

        public float Energy01 { get; private set; } = 1f;
        public bool IsBoosting { get; private set; }

        private void Awake()
        {
            if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>();
            if (input == null) input = GetComponent<VehicleInput>();
            boostMultiplier = Mathf.Clamp(boostMultiplier, 1f, 1.5f);
            capacitySeconds = Mathf.Max(0.1f, capacitySeconds);
            rechargePerSecond = Mathf.Max(0f, rechargePerSecond);
        }

        private void Update()
        {
            bool canBoost = input != null && input.NitroHeld && Energy01 > 0f;
            IsBoosting = canBoost;
            if (canBoost)
                Energy01 = Mathf.Max(0f, Energy01 - Time.deltaTime / capacitySeconds);
            else
                Energy01 = Mathf.Min(1f, Energy01 + rechargePerSecond * Time.deltaTime);

            if (vehicle != null)
                vehicle.SetNitroMultiplier(IsBoosting ? boostMultiplier : 1f);
        }

        private void OnDisable()
        {
            IsBoosting = false;
            if (vehicle != null) vehicle.SetNitroMultiplier(1f);
        }
    }
}