# Task Log: SUIF 3D Multi-Surface Architecture & RetroCrane3D Scene

- **Date**: 2026-12-03
- **Branches**: `feature/3d-ui-surfaces` (`com.reenbo.suif`), `feature/third-scene` (`SUIF_APPEARENCE`)
- **Tier**: Tier 3 (Mission-Critical Architecture + Scene + Verification)

## Summary
Extended `com.reenbo.suif` to support concurrent 2D screen-space overlay and 3D spatial/textured UI surfaces, and built the `RetroCrane3D` 3rd showcase module launched from `WelcomeHubView`.

## Key Changes
### 1. `com.reenbo.suif` (`feature/3d-ui-surfaces`)
- Added `IUISurface`, `UISurfaceKind`, `IUISurfaceRegistry`, and POCO `UISurfaceRegistry`.
- Renamed `UIRoot` -> `OverlayUISurface` (preserving `.meta` GUID) on top of shared `BaseUISurface`, removing `IUIRoot`.
- Added `WorldSpaceUISurface`, `TextureUISurface`, and `UISurfaceMeshRaycastInput` (`MeshCollider` UV raycast bridge via `PanelSettings.SetScreenToPanelSpaceFunction`).
- Updated `ViewCache` (`ViewCacheKey(Type, SurfaceId)`), `ViewFactory` (`surface.MountView` with non-overlay layout normalization), `UIFlow` (surface-targeted open/close + auto-destroy on surface unregister), `UIThemeService` (`InheritGlobalTheme` opt-out + late surface skinning), and `UIWindowManager` (per-surface focus and modal blockers).
- Added `SUIFVContainerExtensions.RegisterSceneUISurfaces` and `ButtonBindingExtensions.ToHold` (`SUIF.R3`).

### 2. `SUIF_APPEARENCE` (`feature/third-scene`)
- Baked pre-populated single-atlas `Dynamic` `SDFAA` fonts (`ChakraPetch-Bold SDF.asset`, `IBMPlexMono-Regular SDF.asset`, `1024x1024`, `pad=6`, `multiAtlas=false`).
- Generated procedural 3D meshes (`CurvedScreenMesh.asset`, `CurvedScreenFrameMesh.asset`, `TabletChassisMesh.asset`).
- Built Addressables additive scene `Assets/Scenes/RetroCrane3D.unity` (`RetroCraneSceneScope`, lightweight WebGL2 URP camera, `PanelInputConfiguration`, `EventSystem`).
- Implemented POCO `ICraneManipulatorService` + `ShowcaseRetroCraneCatalog` (`UI_Data_Modules`), physics `CraneRigController` (3-beam gantry, kinematic carriage, 6 `ConfigurableJoint` chain links + suspended cube), cursor-tilting `ManipulatorView` (`CursorTiltRig`, Cassette Cream + amber CRT + `Painter2D` glyphs + `CrtScanlineEffect` + hold D-pad + `WASD`/Arrows/`R`/`Space`), and 2D overlay `RetroCraneHudView` (`picking-mode="Ignore"` root + `<- BACK TO HUB`).
- Added two top-corner mechanical buttons in `ManipulatorView`: top-left `btn-sim-list` toggling empty `SimulationsListView` (`ListView` overlay) and top-right `btn-cycle-3d-view` cycling existing project Views on `Stage3DSurface` (`Vector3(0, 2, -3.5)`, `IRetroCraneStageService`, with `[ X ]` direct close via `CloseStageView()`), alongside `RetroCraneHudView` (`OverlayUISurface`).
- Updated `com.reenbo.suif` (`package.json` `1.1.0`, `README.md`, `CHANGELOG.md`, `Documentation~/Architecture.md`, `Getting_Started.md`, `CSS_Architecture_SMACSS.md`, `ROADMAP.md`, `.foragents/PROJECT_MEMORY.md`) and `SUIF_APPEARENCE` (`README.md`, `README_RU.md`) documentation.

## Verification
- **EditMode Tests**: `34/34` passed (`unity.exe cmd test run --mode editor`, including `SUIFMultiSurfaceTests` and `RetroCraneTests`).
- **PlayMode & Visual Verification (`game_view`)**: Verified `WelcomeHubView` -> `RetroCrane3D` (left/right views removed, `Stage3DRig` at `(0.00, 2.00, -3.50)`), `CursorTiltRig` (`localEulerAngles: (17.00, 356.90, 0.00)`), `SimulationsListView`, `Stage3DSurface` (`Lifecycle`), closing `Stage3DSurface` via `[ X ]` (`btn-window-close`), and `ReturnToHubAsync` -> `WelcomeHubView` with `0` console errors and `0` console warnings.
- **Raycast Verification**: Verified `EventSystem.current.RaycastAll` hits `WorldDocumentRaycaster` (`manipulator`, `counter-3d`), `PanelRaycaster` (`curved-list` via `UISurfaceMeshRaycastInput`), and 2D `OverlayUISurface` (`hud-back`).
