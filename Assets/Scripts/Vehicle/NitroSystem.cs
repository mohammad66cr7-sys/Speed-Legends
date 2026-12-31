using UnityEngine;

public sealed class NitroSystem : MonoBehaviour
{
    [SerializeField] private VehicleController vehicle;
    [SerializeField, Min(1f)] private float capacity = 5f;
    [SerializeField, Min(0.1f)] private float drainPerSecond = 1f;
    [SerializeField, Min(0.1f)] private float rechargePerSecond = 0.35f;
    public float Amount { get; private set; }
    public float NormalizedAmount => capacity <= 0f ? 0f : Amount / capacity;
    public bool IsActive { get; private set; }

    private void Awake() { Amount = capacity; if (!vehicle) vehicle = GetComponent<VehicleController>(); }
    private void Update()
    {
        bool requested = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Amount > 0f;
        IsActive = requested;
        if (vehicle) vehicle.SetNitroActive(IsActive);
        Amount = Mathf.Clamp(Amount + (IsActive ? -drainPerSecond : rechargePerSecond) * Time.deltaTime, 0f, capacity);
    }
    public void SetActive(bool active) { IsActive = active && Amount > 0f; if (vehicle) vehicle.SetNitroActive(IsActive); }
}