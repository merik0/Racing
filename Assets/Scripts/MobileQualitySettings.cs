using UnityEngine;

/// <summary>
/// Conservative Android defaults. Tune after profiling on the target phone.
/// </summary>
public class MobileQualitySettings : MonoBehaviour
{
    [SerializeField, Range(30, 60)] int targetFps = 60;
    [SerializeField] bool useVSyncInEditor = true;

    void Awake()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFps;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        QualitySettings.antiAliasing = 2;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
#else
        QualitySettings.vSyncCount = useVSyncInEditor ? 1 : 0;
        Application.targetFrameRate = targetFps;
#endif
    }
}