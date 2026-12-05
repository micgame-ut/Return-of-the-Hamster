# MainMenu

## Purpose

Handles the title menu's buttons: Start (with the tutorial popup), Credits and Quit.

## Where it lives

- **Attached to:** `MenuManager` in `Level_1`
- **Requires:** a `MenuTransition`, the buttons and their texts, and a `CreditsPanel`

## Inspector settings

Defaults are the script's own; where a scene or prefab uses something else, it is noted.

| Field | Default | What it changes |
| --- | --- | --- |
| `menuTransition` | none | Played when the level begins. Its duration sets how long the Start text blinks. |
| `startButton / creditsButton` | none | Made non-interactive once pressed. |
| `startButtonText / creditsButtonText` | none | The texts that blink. |
| `blinksPerSecond` | 4 (5 in Level 1) | Blink rate. |
| `creditsBlinkDuration` | 1 (2 in Level 1) | Seconds of blinking before the credits open. |
| `creditsPanel` | none | The panel Credits opens. |
| `tutorialPopup` | none | Asks whether to play the tutorial. Empty means Start goes straight to the level. |

## How it works

- `Start` opens the credits at once if `EndScreen.OpenCreditsOnMenu` was set, then clears the flag.
- `OnStartPressed` disables the button, raises `OnStartClicked`, and either shows the popup or begins.
- `OnTutorialChosen` and `OnTutorialSkipped` both call `BeginGame`, which hides the popup, locks and hides the cursor, plays the transition and blinks the Start text.
- `OnCreditsPressed` blinks the text and opens the credits after `creditsBlinkDuration`.
- `OnQuitPressed` raises `OnQuitClicked`, waits for the quit sound in real time, then quits (or leaves Play mode in the editor). A flag stops a second press.

## Talks to

- **MenuTransition**: `Play(withTutorial)`, `Duration`
- **CreditsPanel**: `OpenCredits`
- **EndScreen**: reads and clears `OpenCreditsOnMenu`
- **UISFX**: listens to `OnStartClicked` and `OnQuitClicked`, and gives `QuitSoundLength`
- **MusicManager**: `StartCredits` when the credits open from an end screen

## Gotchas

- The buttons call these methods through their OnClick lists, so renaming a method unhooks the button.
- `OnOptionsPressed` is empty.
