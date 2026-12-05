# MusicManager

## Purpose

Plays the title, level and credits music, fades between them and changes the level track's speed and pitch. Survives scene loads.

## Where it lives

- **Attached to:** the `AudioManager` prefab
- **Requires:** the music clips; a mixer and mixer group are optional

## Inspector settings

Defaults are the script's own; where a scene or prefab uses something else, it is noted.

| Field | Default | What it changes |
| --- | --- | --- |
| `titleMusic / levelMusic / creditsMusic` | none | The three tracks. |
| `titleVolume / levelVolume / creditsVolume` | 0.8 / 0.7 / 1 | Volume of each, 0 to 1. |
| `playTitleOnStart` | on | Starts the title track at launch. |
| `titleFadeOutTime` | 1 (1.5 on the prefab) | Seconds. |
| `levelFadeInTime / levelFadeOutTime` | 1.5 / 1 | Seconds. |
| `creditsFadeInTime / creditsFadeOutTime` | 0.5 / 0.7 (2.5 / 1 on the prefab) | Seconds. |
| `creditsStartDelay` | 0.5 | Seconds before the credits track starts. |
| `startButtons / creditButtons` | empty | Buttons wired to `StartGame` and `StartCredits` in code. |
| `minSpeed / maxSpeed` | 0.25 / 3 | Limits on speed. |
| `minPitch / maxPitch` | 0.5 / 2 | Limits on pitch. |
| `levelMixer / levelMixerGroup / pitchShifterParam` | none / none / LevelPitchShift | With a mixer, speed and pitch can be set apart. |

## How it works

- `Awake` keeps a single instance, marks it `DontDestroyOnLoad` and makes one looping `AudioSource` for each track.
- `Start` wires the optional buttons and starts the title music.
- `StartGame` swaps title music for level music; `GoToTitle` does the reverse; `StartCredits` and `ReturnToTitle` handle the credits.
- `PauseLevelMusic` and `ResumeLevelMusic` pause the level track. `TrailOffAndStop` slows and fades it when the player dies.
- `SetSpeed`, `SetPitch`, `SpeedUpTo` and `StartContinuousSpeedUp` change playback. With a mixer, the source plays at `speed` and a pitch shifter is set to `pitch ÷ speed`; without one, the source's pitch is `speed × pitch`.
- Fades and ramps are coroutines on unscaled time, so they keep running while the game is paused.

## Talks to

- **GameManager**: `TrailOffAndStop`, `StopLevelMusic`
- **EndScreen**: `GoToTitle`
- **MainMenu, CreditsPanel**: credits and title music
- **MusicRelay, LevelMusicStarter**: start the music
- **MusicSpeedDriver**: `SetSpeed`, `SetPitch`, `IsFadingOut`

## Gotchas

- `GameStarted` is cleared by `PlayTitleMusic`.
- A duplicate `MusicManager` in a newly loaded scene removes only its own component.
