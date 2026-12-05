# LevelMusicStarter

## Purpose

Makes sure the level music is playing when a level loads.

## Where it lives

- **Attached to:** the `AudioManager` prefab
- **Requires:** a `MusicManager` on the same prefab

## Inspector settings

None.

## How it works

`Start` is a coroutine that waits one frame, so `MusicManager.Start` has run. If the game hasn't started its music but the level has already begun (a level with no menu), it calls `StartGame`. If the music had started before, it calls `PlayLevelMusic`.

## Talks to

- **MusicManager**: `GameStarted`, `StartGame`, `PlayLevelMusic`
- **GameManager**: reads `HasStarted`

## Gotchas

- The `AudioManager` survives scene loads, and `Start` runs only once per object.
