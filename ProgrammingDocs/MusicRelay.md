# MusicRelay

## Purpose

Lets buttons in a scene reach the `MusicManager`, which lives on a different, persistent object.

## Where it lives

- **Attached to:** `Menu Canvas` in `Level_1`
- **Requires:** a `MusicManager` in play

## Inspector settings

None.

## How it works

Four methods (`StartGame`, `StartCredits`, `ReturnToTitle`, `GoToTitle`) each call the method of the same name on `MusicManager.Instance`.

## Talks to

- **MusicManager**: all four calls

## Gotchas

- There is no null check: calling these without a `MusicManager` throws an error.
