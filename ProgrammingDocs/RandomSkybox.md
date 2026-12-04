# RandomSkybox

## Purpose

When a level starts, picks one of the baked skies (made by [SkyBaker](SkyBaker.md)) at random, never the one the
previous level used, loads only that one, and shows it as the skybox with the `Starry Sky Baked` shader. That
replaces the live cloud raymarch, which was the most expensive thing in the frame on the arcade PC.

## Where it lives

- **Attached to:** the `Main Camera` object inside `LevelCore.prefab` (`LevelCore / Camera Rig / Camera Shake /
  Main Camera`), next to `SkyboxSpeedController`. Levels 1 to 3 each hold an instance of the prefab.
- **Requires:** `StarrySkyBakedMat` and the baked cubemaps in `Assets/Resources/Skies` (`Sky_1` to `Sky_6`).

## Inspector settings

| Field | Default | What it changes |
| --- | --- | --- |
| `bakedSkyMaterial` | `StarrySkyBakedMat` | The sky material that reads the baked cubemap. It becomes `RenderSettings.skybox` when the level starts. Empty = the scene keeps its live sky |
| `resourceFolder` | `Skies` | The folder inside a `Resources` folder that holds `Sky_1`, `Sky_2` and so on |
| `skyCount` | 6 | How many skies are in that folder. Must match `SkyBaker.SkyCount` |

## How it works

The script has `[DefaultExecutionOrder(-50)]`, so its `Awake` runs before scripts with the default order. That
matters because `SkyboxSpeedController.Awake` copies `RenderSettings.skybox`: it must copy the baked material.

### `Awake`

1. Does nothing if `bakedSkyMaterial` is empty, so the level keeps its live sky.
2. Picks an index. The first time, or with a single sky, any index. Otherwise
   `(lastIndex + 1 + Random.Range(0, skyCount − 1)) % skyCount`: for 6 skies and a last index of 2 the
   candidates are 3, 4, 5, 0, 1, each equally likely, never 2. `lastIndex` is `static`, so it survives the scene
   change.
3. `Resources.Load` loads just that cubemap (`Skies/Sky_<index + 1>`). If it is missing, a warning is logged and
   the live sky is used.
4. Binds it with `Shader.SetGlobalTexture("_BakedSky", cubemap)` and **then** sets
   `RenderSettings.skybox = bakedSkyMaterial`, so the baked sky is never shown without its picture.

### `OnDestroy`

Frees the cubemap with `Resources.UnloadAsset` (about 12 MB), and clears the global texture, but only if it
is still this level's sky. When a level changes, Unity may run the new level's `Awake` before or after the old
level's `OnDestroy`. The check keeps the old object from wiping the sky the new level has just bound. With
`skyCount` 1 it does nothing, because the old and new level would share the same cubemap.

## Talks to

- **SkyboxSpeedController**: runs after this script and copies the baked material. It keeps feeding
  `_Core_Glow_Size`, `_StreamIntensity` and `_StreamOffset`, which the baked shader still uses. `_ScrollOffset`
  no longer does anything.
- **StarrySkyBaked** (shader) and **StarrySkyBakedMat**: read the `_BakedSky` global.
- **GraphicsQuality**: its `_Ray_Steps` change now has no effect on a baked sky.

## Gotchas

- **The scene's own skybox setting stays the live `StarrySkyVolumeMat`.** Only a running game swaps in the baked
  sky, so the Editor's scene view still shows the live one. This also leaves the scene's ambient light unchanged.
- **Skybox rendering in a level that has no `RandomSkybox`** (the Intro) is unaffected.
- **If a level loads but the sky is black,** check that `Sky_1` to `Sky_6` exist in `Assets/Resources/Skies` and
  that `skyCount` matches. A missing file logs a warning and falls back to the live sky.
- **The baked skies don't change during a level.** The star streaks (`StarfieldStreamer`) and the live glow and
  streams supply the sense of motion.
- **Tested** by calling `Awake` and `OnDestroy` 20 times in a row in the Editor: no sky repeated back to back,
  the cubemap and skybox were bound each time, and the global texture was cleared on destroy. Not yet tested in a
  built game.
