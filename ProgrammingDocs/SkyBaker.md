# SkyBaker

## Purpose

An Editor-only tool that turns the live sky shader into still pictures. It renders `StarrySkyVolumeMat` (the
cloud raymarch, the stars and the space colour) into several HDR cubemaps, each with a different cloud offset,
and saves them in `Assets/Resources/Skies`. The game then shows one of them with the cheap `Starry Sky Baked`
shader instead of running the raymarch every frame (see [RandomSkybox.md](RandomSkybox.md) and
[StarrySkyBaked.md](StarrySkyBaked.md)).

Run it from the menu: **Tools → Bake Sky Cubemaps**. It takes under a minute for six skies.

## Where it lives

- **File:** `Assets/Scripts/Editor/SkyBaker.cs`, a static class. It is in an `Editor` folder, so it never ships in
  a build.
- **Requires:** `Assets/Shaders/StarrySkyVolumeMat.mat` (the live sky material, which uses the
  `Starry Sky Volume` graph). Keep that graph and material: they are the source for every re-bake.

## Settings

There are no Inspector fields. The values are `const`s at the top of the script:

| Constant | Value | What it changes |
| --- | --- | --- |
| `SourceMaterialPath` | `Assets/Shaders/StarrySkyVolumeMat.mat` | The sky that is baked |
| `OutputFolder` | `Assets/Resources/Skies` | Where `Sky_1` to `Sky_N` are saved. It must be inside a `Resources` folder so `RandomSkybox` can load one at a time |
| `FaceSize` | 1024 | Pixels per side of each cube face. One loaded sky takes about 12 MB of memory |
| `Supersample` | 2 | Each face is rendered at `FaceSize × Supersample` and averaged down, so stars smaller than a pixel become steady dots |
| `SkyCount` | 6 | How many skies are baked. `RandomSkybox.skyCount` must match |
| `OffsetRange` | 427 | The cloud offsets are spread evenly over 0 to 427, one full repeat of the baked cloud noise |
| `NoGlowSize` | 0.00001 | The Core Glow Size used while baking: the smallest value the shader accepts, so no glow is baked |
| `StarAmount` | 0.05 | `_Star_Amount` while baking (the live material has 0.08). Fewer stars |
| `StarSize` | 0.10 | `_Star_Size` while baking (the live material has 0.08). Slightly bigger, so the faintest star is not lost when averaged |

## How it works

### `Bake`

1. Loads the source material and makes `Assets/Resources/Skies` if needed.
2. Works on a **copy** of the material, so the saved material's values are never changed.
3. Makes a temporary camera (90° field of view, aspect 1, draws only the sky) with a `Skybox` component whose
   material is the copy. The `Skybox` component overrides the scene's skybox for this camera only, so the open
   scene is not touched.
4. Sets the copy's `_Core_Glow_Size` to `NoGlowSize` (the glow grows with the planet, so the game draws it live),
   `_Star_Blink_Speed` and `_Star_Twinkle` to 0 (a still image can't blink, and 0 makes every star fully on), and
   the star amount and size from the constants.
5. For each sky: sets `_ScrollOffset`, renders the six faces, saves them, destroys the temporary cubemap.
6. A `finally` block always destroys the render texture, the camera object and the material copy.

### `RenderFaces`

Points the camera along +X, −X, +Y, −Y, +Z, −Z (with the up vectors in `FaceUps`), renders each face into an
ordinary 2D HDR texture, reads it back, averages each `Supersample × Supersample` block into one pixel
(`Downsample`), flips it upside down (`FlipVertically`) and stores it in an uncompressed `Cubemap`. Unity stores
cube faces flipped vertically compared with a camera image. This was found by testing all 8 flip and swap
combinations against the live shader: only the vertical flip matched (a difference of 0.003 against about 0.2
for the others).

### `SaveCubemap`

Compresses each face to **BC6H** (the block format for HDR images, 8 bits per pixel, keeps values above 1 for
bloom) on `TextureCompressionQuality.Normal`, puts them into a BC6H cubemap, and creates the asset. The cubemap
is made non-readable, so no second copy sits in memory.

## Talks to

- **`StarrySkyVolumeMat`** (the `Starry Sky Volume` graph): the source, through a copy.
- **URP**: the temporary camera renders through the active pipeline.
- **RandomSkybox**: loads the saved `Sky_N` files from `Resources/Skies`.

## Gotchas

- **`Camera.RenderToCubemap` doesn't work here.** Under URP it left every pixel at the same garbage value
  (−23.2), so the six faces are rendered one at a time instead.
- **Re-bake after changing the live sky.** The baked skies are snapshots. Changing the cloud colours, shapes or
  star settings in `StarrySkyVolumeMat` does nothing in the game until you run the bake again. The star amount and
  size used for the bake are the constants above, not the material's values.
- **The glow, the overdrive streams and the stream scroll are not baked.** They stay live in the baked shader.
- **The sky doesn't move and the stars don't twinkle** in the baked version. That is the trade for the speed.
- **All six skies ship in the build** (the build grew by 38 MB, about 6.3 MB each; the `.asset` files in the project are
  12.6 MB each), because they are in a `Resources` folder, but only one is loaded at a time.
- **The bake overwrites** `Sky_1` to `Sky_N`. Changing `SkyCount` to a smaller number leaves the old extra files
  behind, and `RandomSkybox` would not pick them.
- **Tested:** the baked sky matches the live shader to within 0.005 per pixel, and at 1280×1024 the smallest star
  is 3 pixels (the live shader's faintest are 1 pixel).
