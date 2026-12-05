# ScoreBreakdown

## Purpose

Plays the end screen's score breakdown: the total starts at 0, then each source that earned points pops in as a row and the total ticks up.

## Where it lives

- **Attached to:** the `EndScreen` in the `LevelCore` prefab
- **Requires:** a row prefab with a label and a value text, and `GameManager.Score`

## Inspector settings

Defaults are the script's own; where a scene or prefab uses something else, it is noted.

| Field | Default | What it changes |
| --- | --- | --- |
| `rowPrefab` | none | A label text and a value text, in that child order. |
| `labels` | five names (six on the prefab, adding Earlier levels) | One per `Score.ScoreSource`, in the same order. |
| `totalPrefix` | "SCORE " | Text before the total. |
| `segmentDelay` | 0.12 | Seconds between a label and its value. |
| `popScale / popTime` | 1.3 / 0.15 | How large a segment snaps and how long it takes to settle. |
| `countUpTime` | 0.3 | Seconds the total takes to tick up per row. |
| `rowDelay` | 0.4 | Seconds before each row. |
| `skipAction` | none | Pressing it finishes the breakdown at once. |
| `tickInterval` | 0.04 | Seconds between count sounds. |

## How it works

- `EndScreen` calls `Play`, which resets the skip flag and starts `Reveal`.
- `Reveal` goes through the sources in order and skips any with less than 1 point. For each it creates a row (`ShowRow`, using `Pop`), raises `OnRowCounted`, and ticks the total (`CountUp`, raising `OnTick`).
- At the end it raises `OnFinished`.
- All waits use unscaled time, so the breakdown plays while the game is frozen.

## Talks to

- **EndScreen**: calls `Play`, listens to `OnFinished`
- **Score**: `GetSourceTotal`, `Total`
- **UISFX**: listens to `OnRowCounted`, `OnTick`, `OnFinished`

## Gotchas

- `labels` must stay in the same order as `Score.ScoreSource`.
- The rows are created with `Instantiate` and are removed with the scene.
