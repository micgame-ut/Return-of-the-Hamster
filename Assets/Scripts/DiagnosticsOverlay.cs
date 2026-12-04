using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// A diagnostics panel: F3 shows or hides the frame-rate numbers, and F4 cycles the quality level.
// While it is hidden nothing runs each frame, because the keys are read through events.
public class DiagnosticsOverlay : MonoBehaviour
{
    private const bool Enabled = true;   // set to false to leave the overlay out of a build
    private const float WindowSeconds = 0.5f;
    private const float SpikeMs = 33.3f;
    private const float SpikeMemorySeconds = 10f;

    private InputAction toggleAction;
    private InputAction qualityAction;
    private readonly List<InputAction> toggleKeys = new List<InputAction>();

    private float windowTime;
    private int windowFrames;
    private float windowWorstMs;
    private int windowStartGcRuns;

    private float shownFps;
    private float shownAvgMs;
    private float shownWorstMs;
    private int shownGcRuns;
    private readonly Queue<float> spikeTimes = new Queue<float>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        if (!Enabled) return;
        DontDestroyOnLoad(new GameObject("DiagnosticsOverlay", typeof(DiagnosticsOverlay)));
    }

    private void Awake()
    {
        toggleAction = new InputAction(binding: "<Keyboard>/f3");
        toggleAction.performed += _ => enabled = !enabled;
        toggleAction.Enable();

        qualityAction = new InputAction(binding: "<Keyboard>/f4");
        qualityAction.performed += _ => CycleQuality();
        qualityAction.Enable();

        AddToggle("f5", CycleBloom);
        AddToggle("f6", ToggleGrain);
        AddToggle("f7", ToggleSsao);
        AddToggle("f8", CycleScale);
        AddToggle("f2", ToggleHdr);
        AddToggle("f11", ToggleShadows);

        SceneManager.sceneLoaded += OnSceneLoaded;

        enabled = false;
    }

    private void OnEnable()
    {
        windowTime = 0f;
        windowFrames = 0;
        windowWorstMs = 0f;
        windowStartGcRuns = System.GC.CollectionCount(0);
        spikeTimes.Clear();
        BuildText();
    }

    private void Update()
    {
        float deltaMs = Time.unscaledDeltaTime * 1000f;

        windowTime += Time.unscaledDeltaTime;
        windowFrames++;
        windowWorstMs = Mathf.Max(windowWorstMs, deltaMs);
        if (deltaMs > SpikeMs) spikeTimes.Enqueue(Time.unscaledTime);

        while (spikeTimes.Count > 0 && Time.unscaledTime - spikeTimes.Peek() > SpikeMemorySeconds)
            spikeTimes.Dequeue();

        if (windowTime < WindowSeconds) return;

        shownFps = windowFrames / windowTime;
        shownAvgMs = windowTime * 1000f / windowFrames;
        shownWorstMs = windowWorstMs;
        shownGcRuns = System.GC.CollectionCount(0) - windowStartGcRuns;

        windowTime = 0f;
        windowFrames = 0;
        windowWorstMs = 0f;
        windowStartGcRuns = System.GC.CollectionCount(0);
        BuildText();
    }

    private string panelText = "";

    private void BuildText()
    {
        var pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        float renderScale = pipeline != null ? pipeline.renderScale : 1f;
        int renderW = Mathf.RoundToInt(Screen.width * renderScale);
        int renderH = Mathf.RoundToInt(Screen.height * renderScale);

        panelText =
            $"FPS {shownFps:0}   avg {shownAvgMs:0.0} ms   worst {shownWorstMs:0.0} ms\n" +
            $"Spikes (last {SpikeMemorySeconds:0} s, over {SpikeMs:0} ms): {spikeTimes.Count}   GC runs: {shownGcRuns}\n" +
            $"Quality: {QualitySettings.names[QualitySettings.GetQualityLevel()]}\n" +
            $"Window {Screen.width} x {Screen.height}   render {renderW} x {renderH}\n" +
            $"GPU: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType})\n" +
            $"VSync: {QualitySettings.vSyncCount}   monitor {Screen.currentResolution.refreshRateRatio.value:0} Hz\n" +
            ToggleSummary();
    }

    private GUIStyle textStyle;

    private void OnGUI()
    {
        float scale = Screen.height / 1080f;   // sized for 1080p, scaled for other screens
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        textStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.UpperLeft };

        float width = 640f;
        float left = Screen.width / scale - width - 20f;
        GUI.Box(new Rect(left, 20f, width, 260f), GUIContent.none);
        GUI.Label(new Rect(left + 10f, 28f, width - 20f, 245f), panelText, textStyle);
    }

    private void CycleQuality()
    {
        ResetToggles();
        int next = (QualitySettings.GetQualityLevel() + 1) % QualitySettings.names.Length;
        QualitySettings.SetQualityLevel(next, true);

        GraphicsQuality graphics = FindFirstObjectByType<GraphicsQuality>();
        if (graphics != null) graphics.Apply();
        BuildText();
    }

    private void AddToggle(string key, System.Action handler)
    {
        var action = new InputAction(binding: "<Keyboard>/" + key);
        action.performed += _ => { handler(); BuildText(); };
        action.Enable();
        toggleKeys.Add(action);
    }

    private int bloomMode;          // 0 = as the scene has it, 1 = standard filtering, 2 = off
    private bool bloomHqAtStart = true;
    private bool bloomHqKnown;
    private bool grainOff;

    private void CycleBloom()
    {
        bloomMode = (bloomMode + 1) % 3;
        foreach (Volume volume in FindObjectsByType<Volume>(FindObjectsSortMode.None))
        {
            if (!volume.profile.TryGet(out Bloom bloom)) continue;
            if (!bloomHqKnown) { bloomHqAtStart = bloom.highQualityFiltering.value; bloomHqKnown = true; }
            bloom.active = bloomMode != 2;
            bloom.highQualityFiltering.value = bloomMode == 0 && bloomHqAtStart;
        }
    }

    private void ToggleGrain()
    {
        grainOff = !grainOff;
        foreach (Volume volume in FindObjectsByType<Volume>(FindObjectsSortMode.None))
            if (volume.profile.TryGet(out FilmGrain grain)) grain.active = !grainOff;
    }

    private bool ssaoFlipped;

    private bool SsaoOn
    {
        get
        {
            var pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            bool onByDefault = pipeline != null && pipeline.scriptableRenderer == pipeline.GetRenderer(0);
            return onByDefault != ssaoFlipped;
        }
    }

    private void ToggleSsao()
    {
        ssaoFlipped = !ssaoFlipped;
        int index = SsaoOn ? 0 : 1;
        foreach (Camera camera in Camera.allCameras)
        {
            var data = camera.GetUniversalAdditionalCameraData();
            if (data.renderType == CameraRenderType.Base) data.SetRenderer(index);
        }
    }

    private class PipelineBackup
    {
        public float renderScale;
        public bool hdr;
        public float shadowDistance;
    }

    private static readonly float[] RenderScales = { 0f, 0.75f, 0.6f, 0.5f };   // 0 = as the level has it
    private readonly Dictionary<UniversalRenderPipelineAsset, PipelineBackup> backups =
        new Dictionary<UniversalRenderPipelineAsset, PipelineBackup>();
    private int scaleMode;
    private bool hdrOff;
    private bool shadowsOff;

    private UniversalRenderPipelineAsset BackedUpPipeline()
    {
        var pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (pipeline != null && !backups.ContainsKey(pipeline))
            backups[pipeline] = new PipelineBackup { renderScale = pipeline.renderScale, hdr = pipeline.supportsHDR, shadowDistance = pipeline.shadowDistance };
        return pipeline;
    }

    private void RestorePipelines()
    {
        foreach (var pair in backups)
        {
            pair.Key.renderScale = pair.Value.renderScale;
            pair.Key.supportsHDR = pair.Value.hdr;
            pair.Key.shadowDistance = pair.Value.shadowDistance;
        }
        backups.Clear();
        scaleMode = 0;
        hdrOff = false;
        shadowsOff = false;
    }

    private void ResetToggles()
    {
        RestorePipelines();

        foreach (Volume volume in FindObjectsByType<Volume>(FindObjectsSortMode.None))
        {
            if (volume.profile.TryGet(out Bloom bloom)) { bloom.active = true; bloom.highQualityFiltering.value = bloomHqAtStart; }
            if (volume.profile.TryGet(out FilmGrain grain)) grain.active = true;
        }
        bloomMode = 0;
        grainOff = false;

        if (ssaoFlipped)
            foreach (Camera camera in Camera.allCameras)
            {
                var data = camera.GetUniversalAdditionalCameraData();
                if (data.renderType == CameraRenderType.Base) data.SetRenderer(-1);
            }
        ssaoFlipped = false;
        BuildText();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => ResetToggles();

    private void CycleScale()
    {
        var pipeline = BackedUpPipeline();
        if (pipeline == null) return;
        scaleMode = (scaleMode + 1) % RenderScales.Length;
        pipeline.renderScale = scaleMode == 0 ? backups[pipeline].renderScale : RenderScales[scaleMode];
    }

    private void ToggleHdr()
    {
        var pipeline = BackedUpPipeline();
        if (pipeline == null) return;
        hdrOff = !hdrOff;
        pipeline.supportsHDR = !hdrOff && backups[pipeline].hdr;
    }

    private void ToggleShadows()
    {
        var pipeline = BackedUpPipeline();
        if (pipeline == null) return;
        shadowsOff = !shadowsOff;
        pipeline.shadowDistance = shadowsOff ? 0f : backups[pipeline].shadowDistance;
    }

    private string ToggleSummary()
    {
        string bloom = bloomMode == 0 ? "as scene" : bloomMode == 1 ? "standard" : "off";
        string scale = scaleMode == 0 ? "as level" : RenderScales[scaleMode].ToString("0.00");
        return $"F5 bloom: {bloom}   F6 grain: {(grainOff ? "off" : "on")}   F7 SSAO: {(SsaoOn ? "on" : "off")}\n" +
               $"F8 scale: {scale}   F2 HDR: {(hdrOff ? "off" : "on")}   F11 shadows: {(shadowsOff ? "off" : "on")}";
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        toggleAction.Dispose();
        qualityAction.Dispose();
        foreach (var action in toggleKeys) action.Dispose();
        RestorePipelines();
    }

    private void OnApplicationQuit() => RestorePipelines();
}
