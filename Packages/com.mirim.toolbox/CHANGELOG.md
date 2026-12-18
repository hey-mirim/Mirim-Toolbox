# Changelog

All notable changes to this package are documented here.
Format based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), versioning follows [SemVer](https://semver.org/).

## [0.1.0] - 2026-12-18

### Added
- Initial package structure: Core, Netcode, UI, Animation, Editor and Tests assemblies.
- Core: Singleton, ManagersNotifier, ServiceLocator, ToolboxUtils, PlayerPseudonym, PlayerRegion, OnEnableBehavior, RandomEulerAngle.
- Netcode: NetworkSingleton, ClientNetworkTransform.
- Animation: AnimShaderBehavior, ExecuteInOrderAnim, ObjectAnimationBehaviour, breathing/pendulum/pose-swap behaviours, material helpers, ShaderTextWriter, SpriteAtlasUVPass, WorldLayoutBehaviour.
- UI: UIAnimationBehaviour, drag & drop (UI and World2D), tooltip, layout helpers, UI VFX, FadeManager, MultiGraphicButton, OutlinedText, GamepadFocusScope.
- Editor: TextureArrayWizard, TextureExporterWindow.
- Shaders under `Mirim/<2D|UI|PostProcess>/...` (VFX nested per category), Shader Graph sub-graphs under `Mirim/Helpers/...`.
- Dependencies: URP 17 and Shader Graph 17 declared; NaughtyAttributes via OpenUPM; built-in modules Animation (required by NaughtyAttributes), Physics2D and ImageConversion. Verified compiling in an empty project without Netcode.
- Art: utility sprites, VFX particles, icons and Mirim branding.

### Changed (vs. Minikin originals)
- `World2DDragManager`: input via `InputAction` callbacks + drag-follow coroutine instead of `Update`; logs behind `m_verboseLogs`; drop-zone diagnosis uses a registry instead of a scene search.
- `World2DDropZone`: self-registers; rejection logs only when verbose.
- `UIHoverTooltipManager`, `BackgroundScrollEffect`, `UIRotateWithParallax`: coroutines instead of `Update`. `UIRotateWithParallax` fields renamed to `m_` (with `FormerlySerializedAs`).
- `NetworkSingleton`: `FindObjectsByType` instead of deprecated `FindObjectsOfType`.
- `PlayerPseudonym`: hash gets a Murmur3 finalizer so similar ids no longer collide. Names differ from Minikin for the same id.
- `ToolboxUtils.IsValidEmail` returns `false` for null/empty instead of throwing.
- Edit-mode tests for Core: `PlayerPseudonym`, `PlayerRegion`, `ServiceLocator`, `ToolboxUtils`.
- File names now match class names: `WorldLayout.cs`, `UIHoverTooltipManager.cs`, `UIRotateWithParallax.cs`.

### Removed
- `UIAnimationConfigsSO` (empty placeholder).
