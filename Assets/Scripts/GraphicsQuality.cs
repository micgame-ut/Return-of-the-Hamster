using UnityEngine;

// Sets the visual settings that differ between quality levels. Each setting has a Low, Medium and
// High value, chosen by the active quality level. Applied when the level starts, and again when
// DiagnosticsOverlay changes the level.
public class GraphicsQuality : MonoBehaviour
{
    private static readonly int RayStepsId = Shader.PropertyToID("_Ray_Steps");

    [Tooltip("Position in Project Settings > Quality that uses the Low values (0 = top of the list, PC Low).")]
    [SerializeField] private int lowQualityLevel = 0;

    [Tooltip("Position in Project Settings > Quality that uses the Medium values (1 = PC Medium).")]
    [SerializeField] private int mediumQualityLevel = 1;

    [Header("Sky")]
    [Tooltip("PC High. Samples per view ray through the nebula. Higher = smoother, softer clouds; each step costs GPU time.")]
    [SerializeField, Range(4, 48)] private int highRaySteps = 16;

    [Tooltip("PC Medium. Between Low and High. 12 costs about three quarters of 16, with softer clouds than High.")]
    [SerializeField, Range(4, 48)] private int mediumRaySteps = 12;

    [Tooltip("PC Low. Fewer samples = cheaper sky (8 costs about half of 16), but clouds can look grainy or banded.")]
    [SerializeField, Range(4, 48)] private int lowRaySteps = 8;

    private void Start() => Apply();

    public void Apply()
    {
        // Start, not Awake: SkyboxSpeedController swaps in its own copy of the sky in Awake,
        // so by now RenderSettings.skybox is that copy and the .mat asset stays untouched.
        Material sky = RenderSettings.skybox;
        if (sky == null) return;

        int level = QualitySettings.GetQualityLevel();
        int steps = level == lowQualityLevel ? lowRaySteps
                  : level == mediumQualityLevel ? mediumRaySteps
                  : highRaySteps;
        sky.SetFloat(RayStepsId, steps);
    }
}
