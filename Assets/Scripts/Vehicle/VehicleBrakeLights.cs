using UnityEngine;

namespace SpeedLegends
{
    public sealed class VehicleBrakeLights : MonoBehaviour
    {
        [SerializeField] private Renderer[] tailLightRenderers;
        [SerializeField] private Color normalEmission = new Color(0.45f, 0.008f, 0.004f);
        [SerializeField] private Color brakingEmission = new Color(2.2f, 0.035f, 0.018f);
        [SerializeField] private float brakeThreshold = 0.12f;

        private VehicleInput input;
        private MaterialPropertyBlock block;
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        private void Awake()
        {
            input = GetComponent<VehicleInput>();
            block = new MaterialPropertyBlock();
            ApplyEmission(normalEmission);
        }

        private void Update()
        {
            bool braking = input != null && input.Brake > brakeThreshold;
            ApplyEmission(braking ? brakingEmission : normalEmission);
        }

        private void ApplyEmission(Color color)
        {
            if (tailLightRenderers == null) return;
            for (int i = 0; i < tailLightRenderers.Length; i++)
            {
                Renderer target = tailLightRenderers[i];
                if (target == null) continue;
                target.GetPropertyBlock(block);
                block.SetColor(EmissionColor, color);
                target.SetPropertyBlock(block);
            }
        }
    }
}