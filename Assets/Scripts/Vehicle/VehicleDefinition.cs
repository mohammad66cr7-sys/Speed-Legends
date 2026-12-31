using UnityEngine;

namespace SpeedLegends
{
    [CreateAssetMenu(menuName = "Speed Legends/Vehicle Definition", fileName = "Vehicle")]
    public sealed class VehicleDefinition : ScriptableObject
    {
        public string displayName = "Sports Car";
        public GameObject prefab;
        [Range(140f, 360f)] public float maxSpeedKph = 220f;
        [Range(5000f, 16000f)] public float accelerationForce = 9500f;
        [Range(2f, 9f)] public float handling = 5.5f;
        public Color paintColor = Color.red;
    }
}