# 🧠 Project Memory & Active Status: SUIF_APPEARENCE

> **Note:** This file is read by Antigravity agents first. It stores a dry summary of the project state, architectural decisions, and active tasks, eliminating the need to spend tokens scanning source files.

---

## 📌 1. Active Status & Task Tracker

- [x] Committed and pushed initial Unity 6 (`6000.6.7f1`) template to `main`.
- [x] Created `develop` branch as default active branch.
- [x] Cloned `unity6-ai-workflow` (`e:\GIT\unity6-ai-workflow`) and connected `.agents` submodule (`develop` branch).
- [x] Initialized `.foragents/` project memory infrastructure.
- [x] Connected `com.reenbo.suif` (`file:../../SUIF`) and Golden Stack (`UniTask`, `VContainer`, `R3`, `ObservableCollections`, `ZString`, `Addressables`, `NuGetForUnity`) in `Packages/manifest.json`.
- [x] Resolved Unity 6000 compilation: restored NuGet assemblies for R3/ObservableCollections, updated Addressables to 4.1.2, fixed SUIF.R3 assembly definition and USS properties.
- [x] Integrated official Unity CLI (`1.0.0-beta.13`) & `com.unity.pipeline` for live editor introspection, configured Antigravity MCP server (`unity mcp configure antigravity`), and verified 2.5s live EditMode tests.
- [x] **[feature/showcase-hub-foundation]**: Implemented Decoupled Cyberpunk FUI Showcase Hub strictly matching HTML prototype:
  - Addressables group `[UI]` configured with all 7 modular views (`ShowcaseFrameView`, `LifecycleWindowView`, `ReactiveCounterView`, `RecycledListWindowView`, `ModalDialogView`, `InventoryWindowView`, `ThemeMatrixWindowView`).
  - Strict SOLID & Open/Closed Principle: decomposed monolithic view into independent POCO services, ViewModels, and UXML templates.
  - SUIF `AddressablesUIAssetProvider` robust handle caching & error handling.
  - Verified live runtime execution in warm Unity 6 Editor via Unity CLI (0 compilation errors, clean transitions across all 6 navigation modules and modal popup overlay).
  - Resolved window close defect: added `[ X ]` header buttons + `btn-main-close` integration + official Standby state (`ALL BASE WINDOWS CLOSED // STANDBY`).
  - Resolved modal text overflow defect: applied `white-space: normal;` with flex-shrink constraints.
- [x] Merged `feature/showcase-hub-foundation` into `develop` and pushed to remote `origin/develop`.
- [x] Formalized Unity CLI & MCP Tools Standard (v1.3.1) in unity6-ai-workflow with mandatory game_view scene verification, authored architectural whitepaper (docs/unity_cli_mcp_developer_whitepaper.md), and updated .agents submodule.
- [x] **[fix/window-close-management]**: Resolved base window closing defects across all 5 window modules (added `CloseAllBaseWindows()` and `CloseBaseWindow()`); fixed modal overlay backdrop to stretch across full screen (100% width and height); created automated test suite (8/8 passed via warm editor `unity cmd test run`); verified live with MCP `game_view`.
- [x] **[workflow/token-economy-and-profiler]**: Upgraded `unity6-ai-workflow` to v1.4.0:
  - Implemented 4-Tier Task Complexity Architecture (`Tier 0: Micro-Fix`, `Tier 1: Prototype / Spike`, `Tier 2: Standard`, `Tier 3: Mission-Critical`).
  - Added strict subagent blocking in Tier 0 (Fast-Path) for styles and minor fixes, reducing token usage by up to 90%.
  - Added `Task Analyzer` Auto Mode classifier with deterministic keyword and file type detection.
  - Implemented mandatory Pre-Push Cost Summary widget (`.agents/scripts/get-task-cost.ps1`) tracking uncached tokens, prompt cache read, cache hit %, duration, and estimated USD cost.
  - Added `token-cost-profiler` subagent and skill (`.agents/skills/token-cost-profiler/`) with automated background trigger on single-request/task token usage exceeding 25,000 tokens.
- [x] **[rules/suif-effects-and-animations]**: Standardized SUIF UI Effects & Animation Architecture (v1.4.1):
  - Formulated GPU-Driven Vertex Injection Pattern for 1-Draw-Call dynamic batching across animated chamfers and wipes.
  - Prohibited DOM `overflow: hidden` + rotated pseudo-elements due to Stencil/Scissor batch destruction.
  - Documented subpixel anti-aliased mathematical fragment equations and zero-alloc struct lerpers.
- [x] **[feature/cyberpunk-button-animations]**: Implemented dual-layer diagonal wipe button animations in SUIF_APPEARENCE strictly matching HTML prototype:
  - Added `.fui-btn-wipe-edge` (Cyan `#00f0ff`, 0.32s) and `.fui-btn-wipe-fill` (`#f4f4f6`, 0.36s) at `-18deg` across all 6 navigation buttons.
  - Added tactile content shift (`translate: 3px 0;` at 0.24s) and instant color inversion (`#050507` at 0.18s).
  - Added press bounce scale (`scale: 0.985;` at 0.12s) on `:active`.
  - Added close button red wipe (`#ff2a54`) with scale `1.08`.
- [x] **[fix/button-wipe-artifacts]**: Resolved top-left triangular corner clipping and active-button re-hover flash:
  - Expanded wipe quad bounds from 130px to 280px (`height: 280px; top: -116px; width: 560px;`) with vertical centering ($y_{center}=24px$), providing >60px margin of safety to eliminate top-left rotation cutoff.
  - Locked active wipe state (`display: none` on `.fui-btn-wipe-edge`, `transition-duration: 0s` on `.fui-btn-wipe-fill` for `.is-active` and `.is-active-modal`), completely eliminating the re-hover flash glitch.
- [x] **[perf/draw-calls-optimization]**: Eliminated UI Toolkit stencil/transform batch breakers and empty-scene URP overhead without visual changes (`ddc7bc9`, `483f661`, `47a6944`):
  - Replaced 14 rotated/translated child wipe elements + `overflow: hidden` across `.fui-nav-btn`, `.fui-close-btn`, and `.fui-viewport-frame` with zero-stencil `DiagonalWipeEffect` (`MeshGenerationContext.Allocate` + stack-only Sutherland-Hodgman clipping on default UITK shader; `0` vertices in idle/active states).
  - Disabled unused `Main Camera` culling, HDR, MSAA, shadows, depth/opaque copies, PostProcessing, and `PC_Renderer` SSAO on the UI-only `SampleScene`.
  - Reduced Editor DX12 PlayMode Draw Calls from `14–31 DC` down to `5–8 DC` (`7 / 7` EditMode tests passed, `game_view` verified) and Chrome WebGL2 Draw Calls from `76–118 DC` down to `45–66 DC`.
- [x] **[workflow/effects-and-cli-v1.4.3]**: Evolved `.agents` (`unity6-ai-workflow` `develop`, `v1.4.3`) with default-shader `MeshGenerationContext.Allocate` batching pattern, multi-platform UI-only URP checklist, MCP `eval` `GatherDrawStatistics()` audit, comment-free snippet cleanup, and expanded `code-reviewer.md` checklist.
- [x] **[perf/uitk-1-5-draw-calls]**: Standardized SUIF DTO & Zero-Realloc UI across `com.reenbo.suif` and `SUIF_APPEARENCE`:
  - Implemented `FixedTextSlot`, `FixedSlotLabel`, `FixedElementPool<TElement>`, `IViewDto`, `BaseDtoView<TViewModel, TDto>`, `FixedTextWriter<TState>`, `DtoBindingExtensions.ToDto`, and fixed `12-vertex / 24-index` `DiagonalWipeEffect`.
  - Migrated Showcase `Frame`, `ThemeService`, `01_Lifecycle`, `02_Counter`, `03_RecycledList`, `04_Modals`, `05_Inventory`, and `06_ThemeMatrix` to typed DTO structs (`ShowcaseDtoContracts.cs`) + `ShowcaseTextFormatter`.
  - Verified WebGL2 Draw Calls drop from `45–66 DC` down to `1–18 DC` (`RUN BENCHMARK`) and `5–33 DC` (random clicks); Editor DX12 at `2–4 DC`, `15/15` EditMode tests passing.
- [x] **[refactor/clean-suif-data-mvvm]**: Refactored SUIF & Showcase to constraint-free Thin MVVM, DI Formatters, `ScriptableObject` Catalog & Parallel Async Preloader:
  - Replaced `IViewDto`/`BaseDtoView`/`DtoBindingExtensions` with universal constraint-free `BaseDataView<TViewModel, TData>`, `IReactiveDataViewModel<TData>`, `BaseReactiveDataView<TViewModel, TData>`, `DataBindingExtensions.ToData`, and `ViewBinder.FixedSlot`.
  - Moved all domain math, counters, logs, and static catalogs out of ViewModels into DI Domain Services (`LifecycleMonitorService`, `CounterService`, `ModalStateService`, `InventoryService` + `ShowcaseInventoryCatalog.asset` `ScriptableObject`, `RecycledListService`) and unified `BenchmarkTelemetryService.Telemetry` (`FrameTelemetryDto`).
  - Converted `ShowcaseTextFormatter` into injectable DI `IShowcaseTextFormatter` Singleton (startup-cached `FixedTextWriter<T>` delegates, zero global statics), exposed cleanly via `ViewModel.Formatter` with zero `[Inject]` or VContainer references in any View.
  - Added parallel `UniTask.WhenAll` startup preloader (`ShowcaseDataLoader`) + `LoadingSpinnerView` (`UILayer.Topmost`, `DisplayStyle.None` cached); `16/16` EditMode tests & Play Mode `2 DC` (`0` console errors/warnings) verified.
- [x] **[perf/uitk-font-batching]** *(branch `perf/uitk-font-batching` in `SUIF_APPEARENCE` and `SUIF`)*: Completed single-atlas Unity 6.6 ATG font batching optimization & documentation:
  - Discovered Unity 6.6 (`6000.6.7f1`) Advanced Text Generator (ATG) rejects `AtlasPopulationMode.Static` (`"Advanced text system cannot render using static font asset"`). Standardized on pre-populated `AtlasPopulationMode.Dynamic` single-atlas `SDFAA` (`atlasPadding = 6`, `isMultiAtlasTexturesEnabled = false`, `sourceFontFile` assigned, `PanelTextSettings.clearDynamicDataOnBuild = false`).
  - Published [suif-fonts-and-text-batching.md](file:///e:/GIT/SUIF_APPEARENCE/.agents/rules/suif-fonts-and-text-batching.md) (`c13419b`) and [Font_Batching_And_TextSettings_Standard.md](file:///e:/GIT/SUIF/Documentation~/Font_Batching_And_TextSettings_Standard.md) (`9b3ba91`).
  - Re-baked `Schiffbauer-Regular SDF.asset` (`1024x1024`, `pad=6`, `165` glyphs, `Dynamic`), replaced 9 unbaked Showcase UXML Unicode glyphs (`fe5c7e5`), created & wired `ShowcasePanelTextSettings.asset` + `-unity-font-definition` in `CyberpunkTheme.uss` (`c5e1df8`).
  - Verified in Play Mode (`Schiffbauer-Regular SDF Atlas` `refCount=102..104`, `0` OS fallback atlases, `US.dc=2`, `0` console warnings/errors); resolved `[debt/ui-font-textsettings]` in [techdept.md](file:///e:/GIT/SUIF_APPEARENCE/.foragents/techdept.md).
- [ ] **[backlog/suif-batched-effects]**: Tracked in [backlog.md](file:///e:/GIT/SUIF_APPEARENCE/.foragents/backlog.md) (generalize `DiagonalWipeEffect` into `com.reenbo.suif` after upcoming animation tasks and tests).
- [ ] **[debt/webgl2-draw-calls-profiling]**: Tracked in [techdept.md](file:///e:/GIT/SUIF_APPEARENCE/.foragents/techdept.md) (profile remaining WebGL2 `18–33 DC` peaks and tune Inspector card width if needed for wider `Schiffbauer` glyphs at 1280x720).
- [x] **[feature/welcome-hub-launcher]**: Implemented `"Welcome to SUIF"` Parallax Launcher Hub entry screen (`WelcomeHubView`), multi-window `MacOSTahoeView`, and `CyberPunkStyle` (`ShowcaseFrameView`) `<- BACK TO HUB` / `Escape` integration (`feature/welcome-hub-launcher` branched from `develop`):
  - Baked pre-populated single-atlas `Dynamic` `SDFAA` fonts (`Inter-Regular SDF.asset`, `JetBrainsMono-Regular SDF.asset`, `1024x1024`, `pad=6`, `multiAtlas=false`) and rendered all emblems/icons via zero-texture `Painter2D` / `MeshGenerationContext.Allocate` (`0` OS fallback atlases).
  - Implemented 1-Draw-Call `HubBackdropEffect` (4 soft radial glow orbs, 64px architectural grid, 48 interactive particles + constellation filaments) and out-of-phase squircle card levitation/hover/punch motion via `IVisualElementScheduledItem` (`1–4 DC` on Hub).
  - Implemented `MacOSTahoeView` with 7 draggable floating windows reusing existing DI Domain Services, 4 Tahoe theme tokens (`Dark`, `White`, `Indigo`, `Crimson`), `Open All` / `Run Benchmark` / `Close All`, and `21/21` passing EditMode tests.
- [/] **[feature/addressables-so-dto-system]** -> **[x]**: Implemented full `DTO -> ServiceProvider -> Model -> View` system across `com.reenbo.suif`, `SUIF_APPEARENCE`, and `.agents`:
  - Added `IDataProvider`, `IDataLease<TDto>`, `IDtoSource<TDto>`, `ReadOnlyCatalogCache<TKey, TDto>`, and ref-counted `AddressablesDataProvider` in `com.reenbo.suif` (`feature/addressables-so-dto-system`).
  - Replaced hardcoded data across all Showcase modules with 8 Addressables `ScriptableObject` catalogs (`[SerializeField] Dictionary`) in `UI_Data_Bootstrap` and `UI_Data_Modules` (`Pack Together`), plus `ShowcaseInventoryIcons.spriteatlasv2` and URP UITK ShaderGraph `ShowcaseInventoryIcon.mat`.
  - Migrated all Services, `ShowcaseTextFormatter`, ViewModels, and Views (`InventoryWindowView`, `ModalDialogView`, `RecycledListWindowView`, `MacOSTahoeView`) to ref-counted DTO leases (`23/23` EditMode tests, PlayMode RefCount `0 -> 1 -> 0` + `game_view` verified).
  - Evolved `.agents` (`2892b2b`) with `rules/suif-addressables-dto.md`, updated `rules/unity-cli-standard.md`, and `subagents/code-reviewer.md`.
- [x] **[perf/macos-tahoe-draw-calls]**: Reduced `MacOSTahoeView` UI Toolkit Draw Calls from `7 DC` (default) / `21 DC` (`Open All`) down to **`1 DC` everywhere** (`drawRangeCallCount = 1`, `materialSetCount = 1`, `stencilRefChanges = 1`):
  - Removed stencil-masking `overflow: hidden` from `.tahoe-shell`, `.tahoe-nav-label`, `.tahoe-window-stage`, and `.tahoe-floating-window` in `MacOSTahoe.uss`, and clamped floating window Y-drag by full `win.layout.height` in reusable `FloatingWindowDragController` (`Assets/Showcase/Scripts/Common/FloatingWindowDragController.cs`).
  - Replaced both `ScrollView` controls (`tahoe-list-scroll`, `tahoe-inv100-scroll`) in `MacOSTahoeView.uxml` with pooled zero-scissor virtual viewports (`7` rows instead of `60`, `20` inventory slots instead of `100`) driven by `VirtualScrollMath` (`Assets/Showcase/Scripts/Common/VirtualScrollMath.cs`), `VirtualViewportController<TSlot>` (`Assets/Showcase/Scripts/Common/VirtualViewportController.cs`), and `TahoeDesktopService` scroll state — eliminating all `PushView`/`PopView` splits and `UIR Dynamic Atlas` arrow textures.
  - Extracted `FixedTextSlotGroup` (`Assets/Showcase/Scripts/Common/FixedTextSlotGroup.cs`) with deferred post-style tint refresh (`ExecuteLater(16)`) so `FixedTextSlot` labels update vertex tints accurately across runtime theme switches (`Dark`, `White`, `Indigo`, `Crimson`).
  - Verified `25/25` EditMode tests passing and `game_view` PlayMode visual fidelity across `Dark`, `White`, `Indigo`, and `Open All` (`1 DC`).
- [x] **[feature/third-scene]** *(branch `feature/third-scene` in `SUIF_APPEARENCE` + `feature/3d-ui-surfaces` in `SUIF`)*: Adapted `com.reenbo.suif` for multi-surface 2D + 3D rendering and implemented the `RetroCrane3D` 3rd Hub scene:
  - Replaced `UIRoot` / `IUIRoot` with `OverlayUISurface` (preserving `.meta` GUID), `IUISurface`, POCO `IUISurfaceRegistry` / `UISurfaceRegistry`, `BaseUISurface`, `WorldSpaceUISurface`, `TextureUISurface`, `UISurfaceMeshRaycastInput`, composite `ViewCacheKey(Type, SurfaceId)`, surface-aware `UIFlow` / `ViewFactory` / `UIThemeService` / `UIWindowManager`, `SUIFVContainerExtensions.RegisterSceneUISurfaces`, and `ButtonBindingExtensions.ToHold` in `com.reenbo.suif`.
  - Baked pre-populated single-atlas `Dynamic` `SDFAA` fonts (`ChakraPetch-Bold SDF.asset`, `IBMPlexMono-Regular SDF.asset`, `1024x1024`, `pad=6`, `multiAtlas=false`) and generated procedural 3D meshes (`CurvedScreenMesh.asset`, `CurvedScreenFrameMesh.asset`, `TabletChassisMesh.asset`).
  - Built additive `RetroCrane3D.unity` (Addressables `UI_Scenes`) with 3-beam gantry crane + 6-link `ConfigurableJoint` physical chain + hanging cube (`CraneRigController`, `ICraneManipulatorService`), 13-degree cursor-tilting `ManipulatorView` (`WorldSpaceUISurface` + `CursorTiltRig`, Cassette Cream + amber CRT + hold D-pad + `WASD`/Arrows/`R`/`Space`), top-left **Simulations List** (`SimulationsListView` empty `ListView` 2D overlay toggle), top-right **Stage 3D View Cycler** (`RetroCraneStageService` cycling existing project Views on `Stage3DSurface` at `Vector3(0, 2, -3.5)` with `[ X ]` direct close), and simultaneous 2D `RetroCraneHudView` (`OverlayUISurface`, `<- BACK TO HUB`, `Escape`).
  - Updated package documentation across both repositories (`SUIF` bumped to `v1.1.0` with updated `README.md`, `CHANGELOG.md`, `Documentation~/Architecture.md`, `Getting_Started.md`, `CSS_Architecture_SMACSS.md`, `ROADMAP.md`, `.foragents/PROJECT_MEMORY.md`; `SUIF_APPEARENCE` updated `README.md` & `README_RU.md`).
  - Wired `RetroCrane3D` as 3rd card on `WelcomeHubView`, verified `34/34` EditMode tests (`SUIFMultiSurfaceTests`, `RetroCraneTests`) and PlayMode `game_view` + cursor tilt + `SimulationsListView` + `Stage3DSurface` cycling + additive load/unload (`0` console errors/warnings).
- [ ] **Next**: Review and commit/merge `feature/3d-ui-surfaces` (`SUIF`) and `feature/third-scene` (`SUIF_APPEARENCE`) into `develop`.

---

## 📐 2. Architectural Decisions Record (ADR)

* **3-Repo Co-Development**:
  * `e:\GIT\SUIF_APPEARENCE` — Unity 6 showcase project demonstrating all `SUIF` capabilities.
  * `e:\GIT\SUIF` — `com.reenbo.suif` UPM package linked locally via `"file:../../SUIF"`.
  * `e:\GIT\unity6-ai-workflow` — AI workflow rules/subagents linked via `.agents` submodule (`develop`).
* **Golden Technology Stack**:
  * **UI Framework**: `SUIF` (Declarative MVVM + UI Toolkit + SMACSS 5-layer styling).
  * **DI Framework**: **VContainer** (`jp.hadashikick.vcontainer`) — strictly POCO ViewModels (`Lifetime.Transient`) and services (`Lifetime.Singleton`).
  * **Async Engine**: **UniTask** (`com.cysharp.unitask`) — struct-based value-type async/await with mandatory `CancellationToken`.
  * **Reactivity**: **R3** (`com.cysharp.r3`) + **ObservableCollections** (`com.cysharp.observablecollections`).
  * **Zero-Alloc Strings**: **ZString** (`com.cysharp.zstring`).
  * **Asset Streaming**: **Addressables** (`com.unity.addressables`).
  * **Automation & Diagnostics**: **Unity CLI** (`unity` + `com.unity.pipeline`) — mandatory for live recompile and warm test execution.
  * **UI Effects & Batching Standard**: Single static Material Asset per shader type; per-element animation parameters injected via `Vertex.tint`; DOM `overflow: hidden` + rotated pseudo-elements strictly prohibited in hot lists/buttons.
* **Git Policy**:
  * `develop` is the default active branch; all commits and feature work target `develop`.
  * **Mandatory Pre-Push Rule**: Always ask the user `"Push? Да или нет?"` before executing any `git push`.

---

## ⚠️ 3. Known Gotchas & Technical Debt

* *Token Budgeting*: Task logs in `.foragents/logs/` must be written in English and not exceed 200 lines per report.
* *Code Style*: Strictly no inline or block comments (`//`, `/* ... */`) in C# source files per `.agents` rules.
* *UI Toolkit Gotchas*: `TemplateContainer` 0x0 collapse requires `.l-layer > * { flex-grow: 1; }`; `picking-mode="Ignore"` must be set in UXML, not USS.

---

## 📜 4. Last Session Log

* **Date**: 2026-12-03
* **Role**: Primary Agent / Orchestrator
* **Summary**: Adapted `com.reenbo.suif` (`feature/3d-ui-surfaces`, `v1.1.0`) to multi-surface 2D + 3D rendering (`IUISurface`, POCO `IUISurfaceRegistry`, `OverlayUISurface`, `WorldSpaceUISurface`, `TextureUISurface`, `UISurfaceMeshRaycastInput`, composite `ViewCacheKey`, `ButtonBindingExtensions.ToHold`), implemented `RetroCrane3D` (`feature/third-scene`) with physical joint-chain crane rig, cursor-tilting `ManipulatorView` (`CursorTiltRig`), `SimulationsListView`, `Stage3DSurface` at `Vector3(0, 2, -3.5)` (`RetroCraneStageService` + `[ X ]` close), simultaneous 2D `RetroCraneHudView`, updated all package docs (`README.md`, `README_RU.md`, `SUIF/Documentation~/*`), and verified `34/34` EditMode tests + PlayMode `game_view` (`0` console errors/warnings).
