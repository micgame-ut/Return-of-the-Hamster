# MusicSpeedDriver

## Purpose

Speeds up the level music as the player gets faster.

## Where it lives

- **Attached to:** the `AudioManager` prefab
- **Requires:** a `MusicManager`

## Inspector settings

Defaults are the script's own; where a scene or prefab uses something else, it is noted.

| Field | Default | What it changes |
| --- | --- | --- |
| `overdriveSpeed` | 30 | Divides the reported speed. |
| `response` | straight line | Maps that fraction to an intensity from 0 to 1. |
| `idleSpeed / overdriveMusicSpeed` | 1 / 1.4 (1 / 8 on the prefab) | Music speed at intensity 0 and 1. |
| `idlePitch / overdriveMusicPitch` | 1 / 1.15 (1 / 1 on the prefab) | Pitch at intensity 0 and 1. |
| `riseRate / fallRate / reverseFallRate` | 0.5 / 0.25 / 1 | Intensity change per second. |
| `overdriveThreshold` | 0.95 | Intensity at which `InOverdrive` turns on. |

## How it works

Each frame it reads `PlayerMovement.Speed01`, divides it by `overdriveSpeed`, passes it through `response`, moves the intensity toward that value, and sets the music's speed and pitch from it. It does nothing while the level music is fading out.

## Talks to

- **PlayerMovement**: reads `Speed01`
- **MusicManager**: `SetSpeed`, `SetPitch`, `IsFadingOut`
- **GameSFX**: gets this component

## Gotchas

- `Update` replaces anything passed to `ReportSpeed` with `Speed01`.
- `Speed01` runs from 0 to 1 and is divided by `overdriveSpeed` (30), so the intensity stays near 0.03 at most and `InOverdrive` is not reached with the default response. The large `overdriveMusicSpeed` on the prefab is what makes the change audible (at full speed about 1.23×).
