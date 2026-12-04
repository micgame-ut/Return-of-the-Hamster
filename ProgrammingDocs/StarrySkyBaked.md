# Starry Sky Baked

## Purpose

The sky shader the game now uses. It is a copy of [Starry Sky Volume](StarrySkyVolume.md) with the expensive
part, the `Nebula Volume` Sub Graph (cloud raymarch, stars and space colour), replaced by **one read of a baked
cubemap**. The core glow and the overdrive tube streams are kept live. The cubemaps come from
[SkyBaker](SkyBaker.md) and are chosen by [RandomSkybox](RandomSkybox.md).

## Where it lives

- **File:** `Assets/Shaders/Starry Sky Baked.shadergraph` (URP, Unlit, opaque), plus the include
  `Assets/Shaders/BakedSky.hlsl`.
- **Material:** `StarrySkyBakedMat` (its values were copied from `StarrySkyVolumeMat`).
- **Shown by:** `RandomSkybox`, which sets it as `RenderSettings.skybox` when a level starts.
- **Driven by:** `SkyboxSpeedController` (`_Core_Glow_Size`, `_StreamOffset`, `_StreamIntensity`).

## Properties

The graph keeps every property the live graph had, so values copy across and `SkyboxSpeedController` finds its
reference names. **Most of them do nothing now**: everything that fed the `Nebula Volume` node (Clouds: Shape /
Volume / Dust / Palettes, Stars, Sky) is unused and only left on the material. The ones that still matter:

| Property | Used by |
| --- | --- |
| Core Glow Size, Core Glow Color | the `glow` group |
| Stream Center | the `glow` group, and Tube Streams |
| All Streams: … properties, Stream Offset, Stream Intensity | Tube Streams |
| **`_BakedSky`** (not a property: a **global** cubemap set by `RandomSkybox`) | the `bakedSky` group |

## How it works

| Group | Nodes | Meaning |
| --- | --- | --- |
| `dir` | View Direction → Negate → Normalize | The direction from the camera to the sky pixel |
| `bakedSky` | `BakedSky` Custom Function (`BakedSky.hlsl`) | The baked cubemap colour in that direction: `SAMPLE_TEXTURECUBE_LOD(_BakedSky, …)` |
| `glow` | Normalize(Stream Center), Dot, One Minus, Smoothstep, Multiply | Core Glow Color × smoothstep(Core Glow Size → 0, 1 − dot(dir, Stream Center)). The same maths as the glow inside `Nebula Volume`: full at the planet's direction, fading to zero at the glow's edge |
| `skyColor` | Add (bakedSky + glow) | Replaces the cloud node's output |
| `streamOffset`, `tubeStreams`, `streamsFaded` | unchanged | The overdrive streams |
| Base Color | skyColor + streamsFaded | |

The `clouds` group still holds the unused property nodes. The `Nebula Volume` node itself was removed.

`BakedSky.hlsl` declares the global texture at file level (`TEXTURECUBE(_BakedSky); SAMPLER(sampler_BakedSky);`)
and has `BakedSky_float` and `BakedSky_half`.

## Talks to

- **RandomSkybox**: sets the `_BakedSky` global and `RenderSettings.skybox`.
- **SkyboxSpeedController**: copies the material and sets the glow size and the stream values each frame.
- **Tube Streams** (Sub Graph): unchanged.

## Gotchas

- **Without a `_BakedSky` global the sky is empty** (black plus the glow). `RandomSkybox` sets it before showing
  the material.
- **The baked sky is orientation-sensitive.** The bake flips each face vertically to match how a cube is stored;
  the shader samples with the same world direction the live graph used. If you change the bake's faces, check it
  against the live shader.
- **The glow matches the live one.** In the live graph the glow was added after the clouds, and here it is added
  after the baked sky. Tested against the live shader: a difference of 0.005 per pixel with the glow on or off.
- **Edit this graph in place.** It was made from `Starry Sky Volume.shadergraph` by script (see below), so
  copying the live graph over it would bring the cloud node back.
- **It was built by script** (copying the live graph, removing the cloud node, adding the glow nodes and a Custom
  Function). Open it in Unity once to check that it loads and looks right.
- **One shader warning remains in `Starry Sky Volume`** (`pow` of a possibly negative value inside the cloud
  code). It does not apply here, because the cloud code is gone.
