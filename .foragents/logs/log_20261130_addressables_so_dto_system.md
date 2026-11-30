# Execution Log: Addressables ScriptableObject DTO System & Full Showcase Migration

- **Date:** 2026-11-30
- **Branches:** `feature/addressables-so-dto-system` in `SUIF_APPEARENCE` and `SUIF` (branched from `develop`); `.agents` on `develop` (`2892b2b`)
- **Complexity Tier:** Tier 3 (Mission-Critical Architecture)
- **Status:** Completed & Verified (`23/23` EditMode tests passed, PlayMode Addressables RefCount + `game_view` verified)

## 1. Scope & Implemented Components

### 1.1. `com.reenbo.suif` Core & Addressables Infrastructure
- Added `IDataProvider`, `IDataLease<out TDto>`, `IDtoSource<out TDto>`, and `DataRetentionMode` (`RetainAsset`, `ReleaseSourceAfterExtract`) in `Runtime/Core/API/IDataProvider.cs`.
- Added `ReadOnlyCatalogCache<TKey, TDto>` in `Runtime/Core/Common/ReadOnlyCatalogCache.cs` providing $O(1)$ key lookups paired with a flat `TDto[]` / `ReadOnlySpan<TDto>` array for zero-alloc `FixedElementPool` rendering without `IReadOnlyDictionary` enumerator boxing.
- Implemented ref-counted, async-deduplicated `AddressablesDataProvider` in `Runtime/Integrations/Addressables/AddressablesDataProvider.cs`.

### 1.2. Domain `ScriptableObject` Catalogs, `SpriteAtlas`, Shared Material & Addressables
- Created 8 procedural 64x64 inventory icons (`Assets/Showcase/Art/InventoryIcons/*.png`), packed them into `ShowcaseInventoryIcons.spriteatlasv2` (`SpritePackerMode.SpriteAtlasV2`), and created URP UITK Shader Graph `SUIFInventoryIconEffect.shadergraph` + shared `ShowcaseInventoryIcon.mat` (shader registered in `AlwaysIncludedShaders`).
- Migrated `ShowcaseInventoryCatalog` and added 7 domain catalogs (`ShowcaseModalsCatalog`, `ShowcaseLifecycleCatalog`, `ShowcaseCounterCatalog`, `ShowcaseRecycledListCatalog`, `ShowcaseHubCatalog`, `ShowcaseFrameCatalog`, `ShowcaseTahoeCatalog`) using native Unity `6000.6` `[SerializeField] Dictionary<TKey, TEntry>` serialization and `IDtoSource<TDto>`.
- Configured `Pack Together` Addressables groups `UI_Data_Bootstrap` (Hub, Frame, Tahoe) and `UI_Data_Modules` (Inventory, Modals, Lifecycle, Counter, RecycledList) via `Assets/Showcase/Editor/ShowcaseAddressablesDataTool.cs`.

### 1.3. Services, Formatter, ViewModels & Views
- Added `IShowcaseModuleService` and `ScopedCatalogHandle<TAsset, TDto>` in `IShowcasePreloadable.cs`; migrated all 5 module services (`InventoryService`, `ModalStateService`, `LifecycleMonitorService`, `CounterService`, `RecycledListService`) to acquire/release DTO leases on demand.
- Refactored `ShowcaseTextFormatter` to preload bootstrap DTOs via `IDataProvider` (`DataRetentionMode.ReleaseSourceAfterExtract`) and removed all hardcoded item/modal/lifecycle/frame/tahoe content strings from C#.
- Updated `ShowcaseLifetimeScope` (removed `[SerializeField] _inventoryCatalog`, registered `AddressablesDataProvider`), `SampleScene.unity`, `ShowcaseFrameViewModel`, `HubNavigationService`, `InventoryWindowView` (+ UXML/USS icon rendering with shared material & tint), `ModalDialogView`, `RecycledListWindowView`, and `MacOSTahoeView`.

### 1.4. `ai-workflow` Evolution
- Added `.agents/rules/suif-addressables-dto.md`, updated `.agents/rules/unity-cli-standard.md` (unfocused PlayMode `runInBackground` + `game_view` cleanup note), and extended `.agents/subagents/code-reviewer.md` checklist.

## 2. Verification Results
- **Compilation:** `unity recompile` + `unity cmd console status` -> `compilationFailed: false`, `0` errors.
- **EditMode Tests (`unity cmd test run --mode editor --filter SUIF.Showcase.Tests`):** `23/23` passed (`0` failed, `0` skipped), including `AddressablesCatalogs_AllRequiredKeysAreRegistered` and `InventoryService_RefCountsConcurrentAcquiresBeforeReleasingLease`.
- **PlayMode & Visual Verification (`unity cmd start` + `eval` + `game_view`):**
  - Bootstrap preload completed (`Loader=Completed (1/1)`), `InventoryCatalog` stayed unloaded (`InvRef=0`) until `InventoryWindowView` opened (`InvLoaded=True, Count=8, InvRef=1, Mat=ShowcaseInventoryIcon, Icon0=icon_cyb_01`).
  - Closing window / returning to Hub released leases (`InvLoaded=False, InvRef=0`); opening `MacOSTahoeView` acquired shared leases (`InvRef=1`) and released on `ReturnToHubAsync` (`InvRef=0`).
  - Verified `game_view` captures of `InventoryWindowView` (icons + shared material + wrapped inspector text) and `MacOSTahoeView` with `0` console errors and `0` material warnings.
