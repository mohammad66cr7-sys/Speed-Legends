using UnityEngine;

namespace SpeedLegends
{
    /// <summary>Applies a predictable mobile rendering profile without changing gameplay physics.</summary>
    public sealed class MobileQualityConfigurator : MonoBehaviour
    {
        [SerializeField] private int targetFrameRate = 60;
        [SerializeField] private int mobileQualityLevel = 2;
        [SerializeField] private bool disableExpensiveFeatures = true;

        private void Awake()
        {
            Application.targetFrameRate = Mathf.Clamp(targetFrameRate, 30, 60);
            QualitySettings.vSyncCount = 0;
            int level = Mathf.Clamp(mobileQualityLevel, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            QualitySettings.SetQualityLevel(level, true);
            if (disableExpensiveFeatures)
            {
                QualitySettings.antiAliasing = 0;
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.shadowResolution = ShadowResolution.Medium;
                QualitySettings.shadowDistance = 55f;
                QualitySettings.pixelLightCount = 1;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
            }
        }
    }
}
