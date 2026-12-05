# CreditsPanel

## Purpose

Scrolls the credits up the screen, then closes the panel and brings the title music back.

## Where it lives

- **Attached to:** the credits panel in `Level_1` (the old `Menu` scene has one too)
- **Requires:** the credits text's `RectTransform`

## Inspector settings

Defaults are the script's own; where a scene or prefab uses something else, it is noted.

| Field | Default | What it changes |
| --- | --- | --- |
| `_creditsContent` | none | The credits text that scrolls. Put back at its starting position each time the panel opens. |
| `holdDuration` | 3 | Seconds the credits sit still before scrolling. |
| `scrollSpeed` | 3 (150 on the Level 1 credits) | Canvas units per second. |
| `endPositionY` | 0 (545 on the Level 1 credits) | The Y position where scrolling stops. |
| `pauseDuration` | 3 | Seconds the credits stay at the end before the panel closes. |

## How it works

- `Awake` remembers where the text starts.
- `OpenCredits` turns the panel on, resets the text, starts the `PlayCredits` coroutine and raises `OnOpened`.
- `PlayCredits` waits, moves the text up a little each frame until it reaches `endPositionY`, waits again, turns the panel off, raises `OnClosed` and calls `MusicManager.ReturnToTitle`.

## Talks to

- **MainMenu**: calls `OpenCredits`
- **UISFX**: listens to `OnOpened` and `OnClosed`
- **MusicManager**: `ReturnToTitle` when the credits finish

## Gotchas

- `Awake` runs the first time the panel is turned on, so the start position is read then.
- The waits use scaled time, so the credits stop while `Time.timeScale` is 0.
- `Level_1`'s `OptionsPanel` also carries this component, but `MainMenu.OnOptionsPressed` is empty.
