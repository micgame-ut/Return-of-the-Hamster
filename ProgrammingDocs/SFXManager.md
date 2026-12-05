# SFXManager

## Purpose

Plays sound effects through a small pool of audio sources, so they can overlap and each have its own pitch.

## Where it lives

- **Attached to:** the `AudioManager` prefab
- **Requires:** nothing; `GameSFX` and `UISFX` hold the clips

## Inspector settings

Defaults are the script's own; where a scene or prefab uses something else, it is noted.

| Field | Default | What it changes |
| --- | --- | --- |
| `masterVolume` | 1 | Multiplies every effect's volume. |
| `voices` | 8 | How many effects can play at once. |
| `sfxMixerGroup` | none | Optional mixer group. |

## How it works

- `Awake` keeps a single instance and creates `voices` child `AudioSource`s.
- `PlayClip` finds a free source, or reuses the next in rotation when all are busy, and plays the clip with the given volume and pitch.
- `StopAll` stops every source; `SetMasterVolume` affects sounds played afterwards.

## Talks to

- **GameSFX**: `PlayClip`, `MasterVolume`
- **UISFX**: plays its sounds through it

## Gotchas

- When all voices are busy, an older sound is cut off.
