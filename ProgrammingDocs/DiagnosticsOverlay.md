# DiagnosticsOverlay

## Purpose

A small panel that shows frame-rate numbers while the game runs, for checking how it performs on the arcade
PC (or any PC) without a profiler. **F3** shows or hides it. **F4** cycles the quality level while playing,
so Low, Medium and High can be compared in one run with the numbers on screen. **F2, F5 to F8 and F11**
switch single visual features on and off, so what each one costs (and looks like) can be compared live.
Hidden, it costs nothing each frame.

## Where it lives

- **Attached to:** nothing in a scene. `Install` creates one `DiagnosticsOverlay` object when the game starts
  (`RuntimeInitializeOnLoadMethod`, `DontDestroyOnLoad`), the same way `TuningOverlay` is made. It is in every
  scene and every build.
- **Requires:** nothing. `GraphicsQuality` is optional: F4 re-applies its sky setting if the scene has one.

## Inspector settings

None. The values are `const`s at the top of the script:

| Constant | Value | What it changes |
| --- | --- | --- |
| `Enabled` | `true` | `false` leaves the overlay out of a build (`Install` makes nothing) |
| `WindowSeconds` | 0.5 | How often the numbers refresh. Each refresh averages this many seconds of frames |
| `SpikeMs` | 33.3 | A frame longer than this (milliseconds) counts as a spike |
| `SpikeMemorySeconds` | 10 | How long a spike stays in the "Spikes" count |

## The comparison toggles

Each key steps one setting. The panel's last three lines show what every toggle is set to now, so a photo of
the screen records what was on. Pressing **F4** or loading a level puts every toggle back (see `ResetToggles`).

| Key | Setting | Steps |
| --- | --- | --- |
| F5 | Bloom | as the scene has it, then standard filtering (high-quality filtering off), then off |
| F6 | Film Grain | on, off |
| F7 | SSAO | on, off. Starts on or off according to the quality level (Low and High on, Medium off) |
| F8 | Render scale | as the level has it, 0.75, 0.6, 0.5 |
| F2 | HDR | on, off |
| F11 | Shadows | on, off (shadow distance 0 skips the shadow pass) |

F10 and F12 are left out on purpose: Windows treats F10 as a menu key (like Alt) and F12 is the debugger key.

## What the panel shows

| Line | Meaning |
| --- | --- |
| `FPS`, `avg`, `worst` | Frames per second over the last window, the average frame time, and the **longest single frame** in the window. The worst frame is what shows a one-off stutter that the average hides |
| `Spikes` | Frames over `SpikeMs` in the last `SpikeMemorySeconds`, and `GC runs`, the garbage collections in the last window. A spike in a window with GC runs above 0 was likely a collection |
| `Quality` | The active quality level's name |
| `Window` / `render` | The window size, and the size it renders at after the URP asset's render scale (PC Low renders at 0.75) |
| `GPU` | The graphics device name and API. "Microsoft Basic Render Driver" means no real GPU driver is loaded |
| `VSync` / `monitor` | The vsync count (1 = every refresh) and the monitor's refresh rate |

## How it works

### `Install` and `Awake`

`Install` runs once after the first scene loads and makes the object. `Awake` creates two `InputAction`s in
code, bound to `<Keyboard>/f3` and `<Keyboard>/f4`, and enables them. They are separate from the project's
`PlayerInput` actions. F3's `performed` event flips the component's own `enabled`; F4's calls `CycleQuality`.
Then it sets `enabled = false`, so the panel starts hidden.

Because the keys are events on the actions and not code in `Update`, they keep working while the component is
disabled. While `enabled` is false Unity doesn't call `Update` or `OnGUI`, so a hidden overlay does no work.

### `OnEnable`

Runs each time the overlay is switched on. It clears the running totals, remembers the current garbage
collection count, empties the spike queue, and builds the panel text once so it isn't empty at first.

### `Update`: measuring

Each frame, using `Time.unscaledDeltaTime` (so it still works when `Time.timeScale` is 0 on the end screens),
it adds the frame's time and count to the current window, keeps the longest frame, and queues the current time
if the frame was a spike. It removes spikes older than `SpikeMemorySeconds` from the front of the queue.

When the window reaches `WindowSeconds`, it turns the totals into the displayed values
(`FPS = frames ÷ time`, `avg = time × 1000 ÷ frames`, the worst frame, and the GC runs since the window
started), starts a fresh window, and rebuilds the text. The window totals and the displayed values are kept
separate so the numbers stay readable and don't flicker.

### `BuildText` and `OnGUI`

`BuildText` joins the lines into one string. It runs only when the overlay switches on and when a window
closes, so the garbage it makes stays small, which matters because the panel also reports GC runs. `OnGUI`
draws a dark box and the text in the top right corner, scaled by `Screen.height / 1080` like `TuningOverlay`.
The `GUIStyle` is a copy of the default label with a bigger font, made once, so `TuningOverlay`'s font isn't
changed.

### `CycleQuality`

First calls `ResetToggles`. Then moves to the next quality level, wrapping from the last to the first, with
`SetQualityLevel(next, true)`. The URP asset and its renderer switch at once (render scale, shadows, SSAO).
Then it calls `GraphicsQuality.Apply` on the scene's `GraphicsQuality`, if any, so the sky's Ray Steps match
the new level, and refreshes the text.

### `AddToggle`

Makes an `InputAction` for a key, runs the handler method when it is pressed, then rebuilds the panel text. The
actions are kept in `toggleKeys` and disposed in `OnDestroy`. The keys work while the panel is hidden, but there
is nothing on screen to read then.

### The toggle methods

- **`CycleBloom`, `ToggleGrain`:** change the scene's post-processing volume. They use `volume.profile`, which
  is the volume's own copy of its settings, so the saved `SampleSceneProfile` asset is never changed. The
  bloom's starting filtering is read the first time F5 is pressed.
- **`ToggleSsao`:** SSAO is a renderer feature, so this points each Base camera at another renderer with
  `SetRenderer`: index 0 is `PC_Renderer` (SSAO on) and index 1 is `PC_Renderer_Medium` (SSAO off). All three
  URP assets list both renderers in that order. `SsaoOn` works out the current state from the level's default
  renderer and whether F7 has been pressed an odd number of times.
- **`CycleScale`, `ToggleHdr`, `ToggleShadows`:** change the active URP asset directly. In the Editor an asset
  changed in Play mode would be saved, so `BackedUpPipeline` records the render scale, HDR and shadow distance
  the first time an asset is touched, and `RestorePipelines` puts them back (on F4, on a level load, in
  `OnDestroy` and in `OnApplicationQuit`).

### `ResetToggles`

Runs on F4 and on every `SceneManager.sceneLoaded`. It restores the pipeline asset values, turns bloom (with
its starting filtering) and film grain back on, points the cameras back at the asset's default renderer
(`SetRenderer(-1)`), and sets every toggle state to "as it was". The overlay survives
scene loads, but the volumes, cameras and sky are new each time, so the labels and the scene stay in step.

## Talks to

- **GraphicsQuality**: `FindFirstObjectByType` and `Apply()` after F4.
- **The scene's Volumes** (bloom, film grain) and **the cameras' renderer** (SSAO).
- **QualitySettings**, **GraphicsSettings** and the active URP asset: reads the level name and the render
  scale, and sets the level.
- **SystemInfo** and **Screen**: the GPU name, API, window size and refresh rate.

## Gotchas

- **F4 may be remembered.** In a standalone build, changing the quality level in code can be saved by Unity and
  used at the next start, which would override the build's default level. If the `Quality` line isn't what you
  expect after a restart, that's the cause. (Not yet confirmed on the arcade PC.)
- **`OnGUI` makes garbage while the panel is open.** It is small, and the panel is for testing. Turn the
  panel off, or set `Enabled` to `false`, for a final build.
- **The keys aren't in `PlayerInput.inputactions`.** F3 and F4 are created in code, so they aren't in the
  rebinding list, and they work in every scene.
- **Toggles change the pipeline asset itself while they are on.** A normal stop puts it back, but if the Editor
  crashes in the middle of a test, `PC_RP_LowAsset`, `PC_RP_MediumAsset` or `PC_RPAsset` can be left changed.
  Check `git diff Assets/Settings`.
- **The renderer order matters.** F7 assumes renderer 0 has SSAO and renderer 1 does not, in every URP asset.
- **The Editor's numbers mean little.** The Game view shares the Editor's frame time. Read the panel in a build.
- **`worst` includes the first frames after a scene loads,** so a load hitch shows as a spike once.
