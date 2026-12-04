# TuningOverlay

## Purpose

The **Steering Settings** window, which doubles as the pause menu. Press **Tab or Escape** (on the menu, in the tutorial
or while flying) and a window opens with three sliders that change how the mouse steers the ship, and Menu, Restart and
Quit buttons under them. Each one has a short description under it, so a player can
adjust the steering to suit them. The game pauses while it's open. Changes apply live and are saved with `PlayerPrefs`,
so they carry over to the next level and the next session.

(The class keeps its old name, `TuningOverlay`, because `PlayerMovement` and `MenuNavigator` read `TuningOverlay.IsOpen`.
It used to be a full playtest tool with speed, boost, hit, world and display sections. Those were removed for the release.)

## Where it lives

- **Attached to:** nothing in a scene. It makes its own GameObject once, as the game starts
  (`[RuntimeInitializeOnLoadMethod]`), and keeps it between scenes (`DontDestroyOnLoad`).
- **Requires:** `GameManager` with a `Player`. In a scene without one, it does nothing.
- **Switch:** the constant `Enabled` at the top. Set it to `false` to leave the window out of a build.

## Settings

There are no Inspector fields. The constants are `Enabled` and `PrefsKey` (`"SteeringSettings"`).

| Row | Value | Where it lives | Range |
| --- | --- | --- | --- |
| Mouse sensitivity | `mouseSensitivity` | PlayerMovement | 0.5 – 20 |
| Forward lock angle | `forwardThreshold` | PlayerMovement | 0 – 90 |
| Small-movement filter | `minInputForAngle` | PlayerMovement | 0 – 10 |

Each row is a label, a slider and a number box, with its description under it.

## How it works

### `Steering`, `current` and `defaults`

`Steering` holds the three values. `defaults` is what the game started with (read from the player before any save);
`current` is what the sliders edit and what is saved. They are separate objects (a class is a reference type), so `Clone`
copies one by writing it to JSON and reading it back. Reset replaces `current` with a clone of `defaults`.

### Saving

`Save` writes `current` as JSON text into `PlayerPrefs` under `PrefsKey`. It runs when the window closes. `LoadInto` reads
it back with `JsonUtility.FromJsonOverwrite`, so a value missing from the save keeps the game's own value. `PlayerPrefs`
works in a Windows build and in a browser build, unlike a file next to the game.

### `BindLevel` (every level load)

Runs in `Start` for the first scene and from `SceneManager.sceneLoaded` for later ones. With no player it clears `player`
and stops. Otherwise it reads the player's `Tuning` into `defaults`, sets `current` to a clone of it, loads the saved
values over it, and calls `Apply`.

### `Apply`

Gets the player's whole `Tuning`, overwrites only the three steering values, and sends it back with `SetTuning`, so
every other movement value stays as the game has it. Called after loading, and whenever a row changes.

### Tab or Escape, pause and cursor

`Update` reads `Keyboard.current.tabKey` and `escapeKey` directly; either one opens or closes the window. It only works
with a bound player, and only while `CanOpen`: the game isn't over or won.

- **Open:** `IsOpen = true`, `Time.timeScale = 0`, cursor free and visible.
- **Close:** `IsOpen = false`, `Time.timeScale = 1`, cursor locked and hidden, and `Save`.

`PlayerMovement.InputLocked` includes `IsOpen`, so the ship ignores the mouse behind the window.

### The window (`OnGUI`)

Immediate-mode GUI, scaled by screen height from a 1080p layout and centred. `Row` draws the label, slider and number box,
then the description in a wrapped, lighter-coloured `GUIStyle` (made once, because `GUI.skin` only exists inside `OnGUI`).
The number box keeps its own text while it has focus (the `typed` dictionary) so a decimal point can be typed, and a typed
value is clamped to the slider's range. Buttons: **Reset to defaults** and **Close and save**.

### The Menu, Restart and Quit buttons (`DrawLevelButtons`)

A third row of buttons. They don't repeat the end screen's logic: `BindLevel` finds the scene's `EndScreen` and the buttons
call its `Menu`, `Restart` and `Quit`, so scores reset and the quit sound plays exactly as they do on the end screen. Each
button calls `Close` first, which saves the steering values and puts the time and cursor back.

- **Menu** shows once the level is running or the tutorial has started (`IsFlying`). It goes to the title menu.
- **Restart** shows only once the level has started (`HasStarted`). It reloads the level and skips the menu, the same as the
  game-over Restart, so it is hidden in the tutorial and on the title menu where it would skip the intro.
- **Quit** always shows. In the Editor it stops Play mode.

If the scene has no `EndScreen`, the row is left out.

## Talks to

- **PlayerMovement**: `Tuning`, `GetTuning`, `SetTuning`; PlayerMovement reads `IsOpen`.
- **GameManager**: `Player`, `IsGameOver`, `HasWon`, `IsFlying`, `HasStarted`.
- **EndScreen**: `Menu`, `Restart` and `Quit`, called by the three buttons.
- **MenuNavigator**: reads `IsOpen` and ignores the mouse and Space while the window is open.

## Gotchas

- **Players need to know about Tab and Escape.** Nothing in the game says so yet; put it on the itch.io page.
- **Escape in a browser** also releases the browser's mouse capture, so on a WebGL page it may need a second press.
- **Opening it on the menu pauses the menu too** (`Time.timeScale` is 0), so the hamster float and planets freeze while it's open.
- **Saved values win over the Inspector.** If a playtester saved a sensitivity, changing `mouseSensitivity` on `PlayerMovement`
  won't show for them until they press Reset. Clear it in the Editor with `PlayerPrefs.DeleteKey("SteeringSettings")`.
- **Old saves are ignored.** The old `MovementTuning.json` file is no longer read.
- **Turning it off:** set `Enabled` to `false`. `PlayerMovement` still compiles against `TuningOverlay.IsOpen`, which stays `false`.
