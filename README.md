# Return of the Hamster

An arcade-style runner built in Unity by PC-JAM Studios, with movement akin to Gyruss. Apollo, right-hand rodent to
"The Astronaut", has been left on a moon base outside Jupiter and has to make it back to Earth.

![Gameplay](docs/media/gameplay.jpg)

**[Play it on itch.io](https://micgame-ut.itch.io/return-of-the-hamster)** (browser or Windows download).
It was shown to the public on our own arcade cabinet at the Audio Pixel Collider on 19 November 2026.

| ![Title screen](docs/media/title.jpg) | ![The finished arcade cabinet](docs/media/cabinet.jpg) |
| --- | --- |

## The game

- Fly around a circle while asteroids come at you down the screen: dodge them, boost, and pick up power-ups.
- Three levels, ten power-ups and a range of asteroid kinds.
- Combos, close calls, overdrive and a local top-10 leaderboard.

## Controls

| Input | Action |
| --- | --- |
| Mouse or trackball, left and right | Move around the orbit |
| Mouse or trackball, forward and back | Speed up and slow down |
| Space, Enter, Left Ctrl or Left Alt | Boost: sideways if you just moved sideways, otherwise forward |
| Tab or Escape | Steering settings and pause |

## Running the project

1. Install **Unity 6000.3.24f1** (Unity 6.3 LTS).
2. Clone this repository and open the folder in Unity Hub.
3. Open `Assets/Scenes/Levels/Level_1.unity` and press Play.

## Where things are

| Path | What's in it |
| --- | --- |
| `Assets/Scripts` | Gameplay, editor tools and audio scripts |
| [`ProgrammingDocs/`](ProgrammingDocs/README.md) | A doc for each script and shader |
| `Assets/Prefabs/Patterns` | The asteroid wave patterns, made with the Pattern Builder |
| [`PERFORMANCE.md`](PERFORMANCE.md) | Performance notes |
| [`TODO.md`](TODO.md) | The work list kept during the project |

## Team

| Name | Role |
| --- | --- |
| Michael Game | Lead programmer; hamster model, rig and animation; shaders and effects; cabinet fabrication |
| Jovanna "Jo" Molina | Fabrication; programming, including the basic menu |
| Annabelle "Anna" Kim | Music and sound design; art |
| Claire Huang | Art: the hamster's texture and the Mystery star model |
| Patrick Macartney-Filgate | Video (the intro scene); music and sound |

**Special thanks:** Jessie Contour, Jason Huerta, Grace Mondy, Texas Performing Arts, and the Department of Arts and
Entertainment Technologies.

## AI use

The project was built with an AI coding assistant (Claude Code), working under the rules in [`AGENTS.md`](AGENTS.md).

## Third-party assets

| Asset | Source and licence |
| --- | --- |
| Public Pixel font | GGBotNet, [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| Press Start 2P font | The Press Start 2P Project Authors, [SIL Open Font License 1.1](<Assets/Fonts/PressStart2P - OFL.txt>) |
| Liberation Sans font (bundled with TextMesh Pro) | [SIL Open Font License 1.1](<Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt>) |
| EmojiOne sprites (bundled with TextMesh Pro) | EmojiOne |
| Jupiter texture | From its file name, a 2015 Hubble global colour map of Jupiter. Source page to be confirmed |
| Earth, Mars and Moon textures | Source to be confirmed |

## Licence

© 2026 PC-JAM Studios. All rights reserved. You're welcome to read the code; please ask before reusing code, art or
audio. Third-party assets keep their own licences.
