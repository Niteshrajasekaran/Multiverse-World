using UnityEngine;

namespace MultiverseWorld
{
    /// <summary>Balanced high-frame-rate defaults. Actual FPS depends on hardware and render workload.</summary>
    public static class MultiversePerformanceSettings
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Apply()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 120;
            Application.runInBackground = true;
            QualitySettings.antiAliasing = 2;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
            QualitySettings.shadowResolution = ShadowResolution.Medium;
            QualitySettings.shadowDistance = 75f;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.lodBias = 1.5f;
            QualitySettings.maximumLODLevel = 0;
            QualitySettings.softParticles = true;
            QualitySettings.realtimeReflectionProbes = false;
            Time.fixedDeltaTime = 1f / 60f;
        }
    }
}
