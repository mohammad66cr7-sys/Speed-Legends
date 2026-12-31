using UnityEngine;

namespace SpeedLegends
{
    [DefaultExecutionOrder(-1000)]
    public sealed class MobilePerformanceProfile : MonoBehaviour
    {
        [SerializeField, Range(30, 60)] private int targetFrameRate = 45;
        [SerializeField, Range(0, 2)] private int antiAliasing = 2;
        [SerializeField] private bool useVSync = false;

        private void Awake()
        {
            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = useVSync ? 1 : 0;
            QualitySettings.antiAliasing = antiAliasing;
            QualitySettings.shadows = ShadowQuality.HardOnly;
            QualitySettings.shadowResolution = ShadowResolution.Medium;
            QualitySettings.shadowDistance = 45f;
            QualitySettings.lodBias = 0.85f;
            QualitySettings.maximumLODLevel = 0;
            QualitySettings.streamingMipmapsActive = true;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}