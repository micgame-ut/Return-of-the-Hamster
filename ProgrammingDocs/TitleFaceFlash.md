# TitleFaceFlash

## Purpose

Loops a pattern of colour flashes on the face of the 3D title.

## Where it lives

- **Attached to:** the title's face mesh in `Level_1`
- **Requires:** a `Renderer` on the same object

## Inspector settings

Defaults are the script's own; where a scene or prefab uses something else, it is noted.

| Field | Default | What it changes |
| --- | --- | --- |
| `yellow` | yellow | Colour of the long hold that starts each loop. |
| `white` | white | Colour of each flash. |
| `blue` | blue | Colour between flashes and during the second hold. |
| `yellowHold` | 0.7 (1.4 in Level 1) | Seconds of the first hold. |
| `whiteFlash` | 0.12 (0.1 in Level 1) | Seconds of each flash. |
| `blueHold` | 0.75 (0 in Level 1) | Seconds of the blue hold. |
| `pauseAfterFlash` | 1.2 (0.25 in Level 1) | Not read by the script. |

## How it works

- `Awake` gets the renderer and its own copy of the material.
- `FlashLoop` repeats forever: a yellow hold, five white flashes, a blue hold, then three more flashes.

## Talks to

- **nothing**: it works on its own renderer only

## Gotchas

- `Renderer.material` makes a copy of the material that the script never destroys.
- `pauseAfterFlash` has no effect.
