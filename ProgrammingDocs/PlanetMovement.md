# PlanetMovement

## Purpose

Spins a planet slowly around its Y axis.

## Where it lives

- **Attached to:** the planets (for example `Jupiter` in `Level_1` and `Mars` in `LevelCore`)
- **Requires:** nothing

## Inspector settings

Defaults are the script's own; where a scene or prefab uses something else, it is noted.

| Field | Default | What it changes |
| --- | --- | --- |
| `rotationSpeed` | 10 (5 in the levels) | Degrees per second. |

## How it works

`Update` rotates the object by `rotationSpeed × Time.deltaTime` degrees, so the speed is the same at any frame rate.

## Talks to

- **MenuTransition**: reads this component on the menu's near planet

## Gotchas

- It uses scaled time, so planets stop while the game is paused.
