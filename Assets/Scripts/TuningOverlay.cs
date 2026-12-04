using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// The steering settings window: Tab opens it, and the player changes how the mouse steers the ship, live.
// The values are saved with PlayerPrefs, so they carry over to the next level and the next session.
public class TuningOverlay : MonoBehaviour
{
    private const bool Enabled = true;   // set to false to leave the window out of a build
    private const string PrefsKey = "SteeringSettings";

    // True while the window is open. PlayerMovement and the menus ignore input then.
    public static bool IsOpen { get; private set; }

    // The three steering values the window edits.
    [System.Serializable]
    public class Steering
    {
        public float mouseSensitivity, forwardThreshold, minInputForAngle;
    }

    private Steering current = new Steering();    // what the sliders edit, and what gets saved
    private Steering defaults = new Steering();   // the values the game started with, for Reset

    private PlayerMovement player;
    private EndScreen endScreen;   // its Menu, Restart and Quit methods do the work for the window's buttons

    private static Steering Clone(Steering s) => JsonUtility.FromJson<Steering>(JsonUtility.ToJson(s));

    private void Save()
    {
        PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(current));
        PlayerPrefs.Save();
    }

    // Copies the saved values over the ones in target. A value missing from the save keeps what target has.
    private static void LoadInto(Steering target)
    {
        if (!PlayerPrefs.HasKey(PrefsKey)) return;
        try { JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(PrefsKey), target); }
        catch (System.Exception e) { Debug.LogWarning($"Steering: could not read the saved settings: {e.Message}"); }
    }

    // Pushes the values in current into the player, leaving every other movement value as it is.
    private void Apply()
    {
        PlayerMovement.Tuning t = player.GetTuning();
        t.mouseSensitivity = current.mouseSensitivity;
        t.forwardThreshold = current.forwardThreshold;
        t.minInputForAngle = current.minInputForAngle;
        player.SetTuning(t);
    }

    // Runs when a level loads: finds the player, reads its starting values, then applies the saved ones.
    private void BindLevel()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.Player == null) { player = null; return; }   // scenes with no player

        player = gm.Player;
        endScreen = FindFirstObjectByType<EndScreen>(FindObjectsInactive.Include);
        PlayerMovement.Tuning start = player.GetTuning();
        defaults.mouseSensitivity = start.mouseSensitivity;
        defaults.forwardThreshold = start.forwardThreshold;
        defaults.minInputForAngle = start.minInputForAngle;

        current = Clone(defaults);
        LoadInto(current);
        Apply();
    }

    // Makes the window's object once, as the game starts, so no scene needs one for it.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (!Enabled) return;
        DontDestroyOnLoad(new GameObject("TuningOverlay", typeof(TuningOverlay)));
    }

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    // The first level was already loaded before this object existed, so it binds itself too.
    private void Start() => BindLevel();

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => BindLevel();

    // Tab or Escape opens and closes the window.
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (player == null || keyboard == null) return;
        if (!keyboard.tabKey.wasPressedThisFrame && !keyboard.escapeKey.wasPressedThisFrame) return;
        if (IsOpen) Close();
        else if (CanOpen) Open();
    }

    // Not after a game over or win. It works on the menu and in the tutorial too.
    private bool CanOpen => !GameManager.Instance.IsGameOver && !GameManager.Instance.HasWon;

    private void Open()
    {
        IsOpen = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Close()
    {
        IsOpen = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Save();
    }

    private readonly Dictionary<string, string> typed = new Dictionary<string, string>();   // text being typed in a number box
    private GUIStyle descriptionStyle;

    // One row: a label, a slider and a number box, with the description under it. Returns true when the value changed.
    private bool Row(string label, string description, ref float value, float min, float max)
    {
        float before = value;
        GUILayout.BeginHorizontal();
        GUILayout.Label(label, GUILayout.Width(190f));
        value = GUILayout.HorizontalSlider(value, min, max);

        GUI.SetNextControlName(label);
        bool editing = GUI.GetNameOfFocusedControl() == label;
        if (!editing) typed.Remove(label);
        string shown = editing && typed.TryGetValue(label, out string text) ? text : value.ToString("0.##", CultureInfo.InvariantCulture);
        string entered = GUILayout.TextField(shown, GUILayout.Width(64f));
        if (entered != shown)
        {
            typed[label] = entered;
            if (float.TryParse(entered, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed)) value = Mathf.Clamp(parsed, min, max);
        }
        GUILayout.EndHorizontal();

        GUILayout.Label(description, descriptionStyle);
        GUILayout.Space(10f);
        return value != before;
    }

    private void OnGUI()
    {
        if (!IsOpen) return;

        if (descriptionStyle == null)
            descriptionStyle = new GUIStyle(GUI.skin.label) { wordWrap = true, fontSize = 13, normal = { textColor = new Color(0.75f, 0.78f, 0.9f) } };

        float scale = Screen.height / 1080f;   // sized for 1080p, scaled for other screens
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        float width = 620f, height = 590f;
        float screenW = Screen.width / scale, screenH = Screen.height / scale;
        GUILayout.BeginArea(new Rect((screenW - width) / 2f, (screenH - height) / 2f, width, height), GUI.skin.box);

        GUILayout.Label("STEERING SETTINGS     Tab: close and save");
        GUILayout.Space(8f);

        bool changed = false;
        changed |= Row("Mouse sensitivity",
            "How far the ship moves around the ring for each bit of sideways mouse movement. Higher = twitchier steering, lower = steadier.",
            ref current.mouseSensitivity, 0.5f, 20f);
        changed |= Row("Forward lock angle",
            "Pushing the mouse mostly forward speeds you up. Sideways drift inside this angle of straight forward is ignored, so you don't steer by accident. 0 = off, higher = more forgiving.",
            ref current.forwardThreshold, 0f, 90f);
        changed |= Row("Small-movement filter",
            "Mouse movements smaller than this (in pixels per frame) are too tiny to tell which way you meant, so the forward lock isn't applied. Raise it if tiny jitters steer you.",
            ref current.minInputForAngle, 0f, 10f);
        if (changed) Apply();

        GUILayout.FlexibleSpace();
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Reset to defaults")) { current = Clone(defaults); Apply(); }
        if (GUILayout.Button("Close and save")) Close();
        GUILayout.EndHorizontal();

        DrawLevelButtons();
        GUILayout.EndArea();
    }

    // Menu, Restart and Quit. Menu and Restart only make sense once the level is running or the tutorial has started:
    // on the title menu there is nothing to leave, and Restart would skip the menu and start the level.
    private void DrawLevelButtons()
    {
        if (endScreen == null) return;
        GameManager gm = GameManager.Instance;

        GUILayout.Space(6f);
        GUILayout.BeginHorizontal();
        if (gm.IsFlying && GUILayout.Button("Menu")) { Close(); endScreen.Menu(); }
        if (gm.HasStarted && GUILayout.Button("Restart")) { Close(); endScreen.Restart(); }
        if (GUILayout.Button("Quit")) { Close(); endScreen.Quit(); }
        GUILayout.EndHorizontal();
    }
}
