using UnityEngine;

namespace SpeedLegends
{
    [CreateAssetMenu(menuName = "Speed Legends/Vehicle Catalog", fileName = "VehicleCatalog")]
    public sealed class VehicleCatalog : ScriptableObject
    {
        public VehicleDefinition[] vehicles;
        public int Count => vehicles == null ? 0 : vehicles.Length;

        public VehicleDefinition Get(int index)
        {
            if (Count == 0) return null;
            return vehicles[Mathf.Clamp(index, 0, Count - 1)];
        }
    }
}