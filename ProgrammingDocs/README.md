# Programming Documentation

This folder has one Markdown file per script in `Assets/Scripts`, and one per Shader Graph or Sub Graph
in `Assets/Shaders`. Each file explains
the approach and logic behind its script: what it does, how it does it, and why.

Only hand-written scripts are documented. Auto-generated ones (like `PlayerInput.cs`, which Unity
generates from `Assets/Settings/PlayerInput.inputactions`) are left out.

It lives outside `Assets/` so Unity does not import these files.

## Scripts

| Script | Doc | Status |
| --- | --- | --- |
| AsteroidBehavior.cs | [AsteroidBehavior.md](AsteroidBehavior.md) | Done |
| BoostRing.cs | [BoostRing.md](BoostRing.md) | Done |
| CameraShake.cs | [CameraShake.md](CameraShake.md) | Done |
| CloseCallZone.cs | [CloseCallZone.md](CloseCallZone.md) | Done |
| Editor/CloudNoiseBaker.cs | [CloudNoiseBaker.md](CloudNoiseBaker.md) | Done |
| Editor/SkyBaker.cs | [SkyBaker.md](SkyBaker.md) | Written from the code; the bake was verified against the live shader in the Editor, not yet seen in a build |
| DangerWarning.cs | [DangerWarning.md](DangerWarning.md) | Done |
| DiagnosticsOverlay.cs | [DiagnosticsOverlay.md](DiagnosticsOverlay.md) | Written from the code, untested in Play mode (the F-key toggles and F4 untested) |
| EffectPool.cs | [EffectPool.md](EffectPool.md) | Done |
| EndScreen.cs | [EndScreen.md](EndScreen.md) | Done |
| ExhaustFlame.cs | [ExhaustFlame.md](ExhaustFlame.md) | Done |
| FreeBoostPips.cs | [FreeBoostPips.md](FreeBoostPips.md) | Done |
| GameManager.cs | [GameManager.md](GameManager.md) | Done |
| Audio/GameSFX.cs | [GameSFX.md](GameSFX.md) | Done (new power-up slots and low-life loop untested in Play mode) |
| Audio/UISFX.cs | [UISFX.md](UISFX.md) | Done |
| TutorialManager.cs | [TutorialManager.md](TutorialManager.md) | Done |
| IntroPlayer.cs | [IntroPlayer.md](IntroPlayer.md) | Done |
| LeaderboardStore.cs | [LeaderboardStore.md](LeaderboardStore.md) | Done |
| NameEntry.cs | [NameEntry.md](NameEntry.md) | Done |
| LeaderboardPanel.cs | [LeaderboardPanel.md](LeaderboardPanel.md) | Done |
| GraphicsQuality.cs | [GraphicsQuality.md](GraphicsQuality.md) | Done |
| HamsterAnimationDriver.cs | [HamsterAnimationDriver.md](HamsterAnimationDriver.md) | Done |
| HamsterMenuFloat.cs | [HamsterMenuFloat.md](HamsterMenuFloat.md) | Done |
| LevelConfig.cs | [LevelConfig.md](LevelConfig.md) | Done |
| LevelTimer.cs | [LevelTimer.md](LevelTimer.md) | Done |
| MagnetMirror.cs | [MagnetMirror.md](MagnetMirror.md) | Done |
| MenuNavigator.cs | [MenuNavigator.md](MenuNavigator.md) | Done |
| MenuTransition.cs | [MenuTransition.md](MenuTransition.md) | Done |
| MultiplierDisplay.cs | [MultiplierDisplay.md](MultiplierDisplay.md) | Done |
| ObjectSpawner.cs | [ObjectSpawner.md](ObjectSpawner.md) | Done |
| OrbitRing.cs | [OrbitRing.md](OrbitRing.md) | Done |
| OrbitSettings.cs | [OrbitSettings.md](OrbitSettings.md) | Done |
| OverdriveTally.cs | [OverdriveTally.md](OverdriveTally.md) | Done |
| PatternCopy.cs | [PatternCopy.md](PatternCopy.md) | Done |
| Editor/PatternFairness.cs | [PatternFairness.md](PatternFairness.md) | Done |
| PatternGizmos.cs | [PatternGizmos.md](PatternGizmos.md) | Done |
| Editor/PatternGizmosEditor.cs | [PatternGizmosEditor.md](PatternGizmosEditor.md) | Done |
| PatternTest.cs | [PatternTest.md](PatternTest.md) | Done |
| PlayerCamera.cs | [PlayerCamera.md](PlayerCamera.md) | Done |
| PlayerDeath.cs | [PlayerDeath.md](PlayerDeath.md) | Done |
| PlayerHealth.cs | [PlayerHealth.md](PlayerHealth.md) | Done |
| PlayerBomb.cs | [PlayerBomb.md](PlayerBomb.md) | Done |
| PlayerInvincibility.cs | [PlayerInvincibility.md](PlayerInvincibility.md) | Done |
| PlayerJackpot.cs | [PlayerJackpot.md](PlayerJackpot.md) | Done |
| PlayerLance.cs | [PlayerLance.md](PlayerLance.md) | Done (untested in Play mode) |
| PlayerSlim.cs | [PlayerSlim.md](PlayerSlim.md) | Done |
| ColorPalette.cs | [ColorPalette.md](ColorPalette.md) | Done (untested in Play mode) |
| PaletteApplier.cs | [PaletteApplier.md](PaletteApplier.md) | Done (untested in Play mode) |
| PaletteRole.cs | [PaletteRole.md](PaletteRole.md) | Done |
| PaletteTargets.cs | [PaletteTargets.md](PaletteTargets.md) | Done (untested in Play mode) |
| PlayerWarp.cs | [PlayerWarp.md](PlayerWarp.md) | Done (untested in Play mode) |
| PlayerMovement.cs | [PlayerMovement.md](PlayerMovement.md) | Done |
| PlayerShell.cs | [PlayerShell.md](PlayerShell.md) | Done |
| PlayerTwins.cs | [PlayerTwins.md](PlayerTwins.md) | Done |
| PostFXPulse.cs | [PostFXPulse.md](PostFXPulse.md) | Done |
| PooledEffect.cs | [PooledEffect.md](PooledEffect.md) | Done |
| PowerUp.cs | [PowerUp.md](PowerUp.md) | Done |
| QuestionMarkBillboard.cs | [QuestionMarkBillboard.md](QuestionMarkBillboard.md) | Done (untested in Play mode) |
| RunStats.cs | [RunStats.md](RunStats.md) | Done |
| Score.cs | [Score.md](Score.md) | Done |
| ScorePopups.cs | [ScorePopups.md](ScorePopups.md) | Done |
| SkyboxSpeedController.cs | [SkyboxSpeedController.md](SkyboxSpeedController.md) | Done |
| RandomSkybox.cs | [RandomSkybox.md](RandomSkybox.md) | Written from the code; logic tested in the Editor, not yet in a build |
| SpawnableTemplate.cs | [SpawnableTemplate.md](SpawnableTemplate.md) | Done |
| StarfieldStreamer.cs | [StarfieldStreamer.md](StarfieldStreamer.md) | Done |
| TuningOverlay.cs | [TuningOverlay.md](TuningOverlay.md) | Done |
| TwinCopy.cs | [TwinCopy.md](TwinCopy.md) | Done |
| CreditsPanel.cs | [CreditsPanel.md](CreditsPanel.md) | Written from the code |
| MainMenu.cs | [MainMenu.md](MainMenu.md) | Written from the code |
| PlanetMovement.cs | [PlanetMovement.md](PlanetMovement.md) | Written from the code |
| ScoreBreakdown.cs | [ScoreBreakdown.md](ScoreBreakdown.md) | Written from the code |
| TitleFaceFlash.cs | [TitleFaceFlash.md](TitleFaceFlash.md) | Written from the code |
| Audio/LevelMusicStarter.cs | [LevelMusicStarter.md](LevelMusicStarter.md) | Written from the code |
| Audio/MusicManager.cs | [MusicManager.md](MusicManager.md) | Written from the code |
| Audio/MusicRelay.cs | [MusicRelay.md](MusicRelay.md) | Written from the code |
| Audio/MusicSpeedDriver.cs | [MusicSpeedDriver.md](MusicSpeedDriver.md) | Written from the code |
| Audio/SFXManager.cs | [SFXManager.md](SFXManager.md) | Written from the code |

## Shaders

| Graph | Doc | Status |
| --- | --- | --- |
| Asteroid Outline.shadergraph | [AsteroidOutline.md](AsteroidOutline.md) | Done |
| Asteroid Phase.shadergraph | [AsteroidPhase.md](AsteroidPhase.md) | Done |
| Asteroid Rock.shadergraph | [AsteroidRock.md](AsteroidRock.md) | Done |
| Black Hole.shadergraph | [BlackHole.md](BlackHole.md) | Done |
| CRT Screen.shadergraph | [CRTScreen.md](CRTScreen.md) | Done |
| Frost Gas.shadergraph | [FrostGas.md](FrostGas.md) | Done |
| Frost Rock.shadergraph | [FrostRock.md](FrostRock.md) | Done |
| Frost Trail.shadergraph | [FrostTrail.md](FrostTrail.md) | Done |
| Heatwave.shadersubgraph | [Heatwave.md](Heatwave.md) | Done |
| Mystery Star.shadergraph | [MysteryStar.md](MysteryStar.md) | Done |
| Nebula Clouds.shadersubgraph | [NebulaClouds.md](NebulaClouds.md) | Done |
| Nebula Volume.shadersubgraph | [NebulaVolume.md](NebulaVolume.md) | Done |
| Radial Streams.shadersubgraph | [RadialStreams.md](RadialStreams.md) | Done |
| Rainbow Overlay.shadergraph | [RainbowOverlay.md](RainbowOverlay.md) | Done |
| Ring Glow.shadergraph | [RingGlow.md](RingGlow.md) | Done |
| Starry Sky.shadergraph | [StarrySky.md](StarrySky.md) | Done |
| Starry Sky Baked.shadergraph | [StarrySkyBaked.md](StarrySkyBaked.md) | Written from the saved graph; built by script, please open it in Unity to check |
| Starry Sky Volume.shadergraph | [StarrySkyVolume.md](StarrySkyVolume.md) | Done |
| Triplanar Noise.shadersubgraph | [TriplanarNoise.md](TriplanarNoise.md) | Done |
| Tube Streams.shadersubgraph | [TubeStreams.md](TubeStreams.md) | Done |

## Template

Each doc follows this structure (see [_Template.md](_Template.md)):

1. **Purpose**: what the script is for, in a sentence or two
2. **Where it lives**: which GameObject it goes on and what it needs from other scripts
3. **Inspector settings**: the tunable fields and what they change
4. **How it works**: the logic, walked through in the order it runs
5. **Talks to**: other scripts it reads from or calls
6. **Gotchas**: things that are easy to break or easy to forget
