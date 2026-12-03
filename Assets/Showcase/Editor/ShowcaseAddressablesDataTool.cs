using System;
using System.Collections.Generic;
using System.Reflection;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Data;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

namespace SUIF.Showcase.Editor
{
    public static class ShowcaseAddressablesDataTool
    {
        private const string DataFolder = "Assets/Showcase/Data";
        private const string IconsFolder = "Assets/Showcase/Art/InventoryIcons";
        private const string BootstrapGroupName = "UI_Data_Bootstrap";
        private const string ModulesGroupName = "UI_Data_Modules";

        [MenuItem("SUIF Showcase/Data/Seed & Register All Addressables DTO Catalogs")]
        public static void SeedAndRegisterAll()
        {
            SeedInventoryCatalog();
            SeedModalsCatalog();
            SeedLifecycleCatalog();
            SeedCounterCatalog();
            SeedRecycledListCatalog();
            SeedRetroCraneCatalog();
            SeedHubCatalog();
            SeedFrameCatalog();
            SeedTahoeCatalog();

            AssetDatabase.SaveAssets();
            RegisterAddressablesGroups();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SUIF Showcase] Seeded and registered all 8 Addressables DTO catalogs.");
        }

        [MenuItem("SUIF Showcase/Data/Validate Addressables DTO Catalogs")]
        public static void ValidateAll()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                throw new InvalidOperationException("AddressableAssetSettings not found.");
            }

            string[] requiredKeys =
            {
                ShowcaseDataKeys.HubCatalog,
                ShowcaseDataKeys.FrameCatalog,
                ShowcaseDataKeys.TahoeCatalog,
                ShowcaseDataKeys.InventoryCatalog,
                ShowcaseDataKeys.ModalsCatalog,
                ShowcaseDataKeys.LifecycleCatalog,
                ShowcaseDataKeys.CounterCatalog,
                ShowcaseDataKeys.RecycledListCatalog,
                ShowcaseDataKeys.RetroCraneCatalog
            };

            var found = new HashSet<string>(StringComparer.Ordinal);
            foreach (var group in settings.groups)
            {
                if (group == null) continue;
                foreach (var entry in group.entries)
                {
                    if (entry != null)
                    {
                        found.Add(entry.address);
                    }
                }
            }

            foreach (var key in requiredKeys)
            {
                if (!found.Contains(key))
                {
                    throw new InvalidOperationException($"Missing Addressables DTO catalog key: {key}");
                }
            }

            Debug.Log("[SUIF Showcase] Validated all 8 Addressables DTO catalog keys.");
        }

        private static void RegisterAddressablesGroups()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                throw new InvalidOperationException("AddressableAssetSettings not found.");
            }

            var bootstrapGroup = GetOrCreatePackedGroup(settings, BootstrapGroupName);
            var modulesGroup = GetOrCreatePackedGroup(settings, ModulesGroupName);

            RegisterAsset(settings, bootstrapGroup, $"{DataFolder}/ShowcaseHubCatalog.asset", ShowcaseDataKeys.HubCatalog);
            RegisterAsset(settings, bootstrapGroup, $"{DataFolder}/ShowcaseFrameCatalog.asset", ShowcaseDataKeys.FrameCatalog);
            RegisterAsset(settings, bootstrapGroup, $"{DataFolder}/ShowcaseTahoeCatalog.asset", ShowcaseDataKeys.TahoeCatalog);

            RegisterAsset(settings, modulesGroup, $"{DataFolder}/ShowcaseInventoryCatalog.asset", ShowcaseDataKeys.InventoryCatalog);
            RegisterAsset(settings, modulesGroup, $"{DataFolder}/ShowcaseModalsCatalog.asset", ShowcaseDataKeys.ModalsCatalog);
            RegisterAsset(settings, modulesGroup, $"{DataFolder}/ShowcaseLifecycleCatalog.asset", ShowcaseDataKeys.LifecycleCatalog);
            RegisterAsset(settings, modulesGroup, $"{DataFolder}/ShowcaseCounterCatalog.asset", ShowcaseDataKeys.CounterCatalog);
            RegisterAsset(settings, modulesGroup, $"{DataFolder}/ShowcaseRecycledListCatalog.asset", ShowcaseDataKeys.RecycledListCatalog);
            RegisterAsset(settings, modulesGroup, $"{DataFolder}/ShowcaseRetroCraneCatalog.asset", ShowcaseDataKeys.RetroCraneCatalog);

            EditorUtility.SetDirty(settings);
        }

        private static AddressableAssetGroup GetOrCreatePackedGroup(AddressableAssetSettings settings, string groupName)
        {
            var group = settings.FindGroup(groupName);
            if (group == null)
            {
                group = settings.CreateGroup(groupName, false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            }

            var bundledSchema = group.GetSchema<BundledAssetGroupSchema>() ?? group.AddSchema<BundledAssetGroupSchema>();
            bundledSchema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;
            bundledSchema.IncludeInBuild = true;
            EditorUtility.SetDirty(bundledSchema);

            if (group.GetSchema<ContentUpdateGroupSchema>() == null)
            {
                group.AddSchema<ContentUpdateGroupSchema>();
            }

            EditorUtility.SetDirty(group);
            return group;
        }

        private static void RegisterAsset(AddressableAssetSettings settings, AddressableAssetGroup group, string assetPath, string address)
        {
            var guid = AssetDatabase.AssetPathToGUID(assetPath);
            if (string.IsNullOrEmpty(guid))
            {
                throw new InvalidOperationException($"Asset not found at '{assetPath}'.");
            }

            var entry = settings.CreateOrMoveEntry(guid, group, false, false);
            entry.address = address;
            EditorUtility.SetDirty(entry.parentGroup);
        }

        private static TAsset LoadOrCreateAsset<TAsset>(string assetPath) where TAsset : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(assetPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<TAsset>();
                AssetDatabase.CreateAsset(asset, assetPath);
            }

            return asset;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null)
            {
                throw new MissingFieldException(target.GetType().Name, fieldName);
            }

            field.SetValue(target, value);
        }

        private static void SeedInventoryCatalog()
        {
            var asset = LoadOrCreateAsset<ShowcaseInventoryCatalog>($"{DataFolder}/ShowcaseInventoryCatalog.asset");
            var sharedMat = AssetDatabase.LoadAssetAtPath<Material>($"{DataFolder}/ShowcaseInventoryIcon.mat");

            var dict = new Dictionary<string, InventoryItemEntry>(StringComparer.Ordinal)
            {
                ["CYB_01"] = new InventoryItemEntry
                {
                    DisplayCode = "CYB_01",
                    Name = "MANTIS_BLADE_MK4",
                    Category = "CYBERWARE",
                    Description = "High-frequency thermal monowire edge with neural reflex link.",
                    WeightKg = 4.2f,
                    RarityBadge = "[ICONIC]",
                    StatPrefix = "",
                    StatSuffix = " DPS",
                    StatValue = 940,
                    Icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsFolder}/icon_cyb_01.png"),
                    EffectTint = new Color(1f, 0.25f, 0.42f, 1f)
                },
                ["OPT_02"] = new InventoryItemEntry
                {
                    DisplayCode = "OPT_02",
                    Name = "KIROSHI_ORACLE_V3",
                    Category = "OPTICS",
                    Description = "Threat-highlighting FUI target reticle overlay with wall-penetrating sonar.",
                    WeightKg = 0.4f,
                    RarityBadge = "[SPEC_OPS]",
                    StatPrefix = "",
                    StatSuffix = "X ZOOM",
                    StatValue = 16,
                    Icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsFolder}/icon_opt_02.png"),
                    EffectTint = new Color(0f, 0.94f, 1f, 1f)
                },
                ["DECK_03"] = new InventoryItemEntry
                {
                    DisplayCode = "DECK_03",
                    Name = "NETWATCH_RIPPLER",
                    Category = "CYBERDECK",
                    Description = "Spreads quickhack daemons across 4 adjacent subnet nodes.",
                    WeightKg = 1.1f,
                    RarityBadge = "[LEGENDARY]",
                    StatPrefix = "",
                    StatSuffix = " RAM",
                    StatValue = 32,
                    Icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsFolder}/icon_deck_03.png"),
                    EffectTint = new Color(1f, 0.72f, 0.16f, 1f)
                },
                ["MOD_04"] = new InventoryItemEntry
                {
                    DisplayCode = "MOD_04",
                    Name = "R3_KERNEL_BOOSTER",
                    Category = "CHIPWARE",
                    Description = "Accelerates MVVM reactive property bindings with zero GC spikes.",
                    WeightKg = 0.1f,
                    RarityBadge = "[RARE]",
                    StatPrefix = "+",
                    StatSuffix = "% TICK",
                    StatValue = 45,
                    Icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsFolder}/icon_mod_04.png"),
                    EffectTint = new Color(0.35f, 0.78f, 1f, 1f)
                },
                ["STIM_05"] = new InventoryItemEntry
                {
                    DisplayCode = "STIM_05",
                    Name = "MAXDOC_INHALER",
                    Category = "CONSUMABLE",
                    Description = "Instant nanite tissue reconstruction compound.",
                    WeightKg = 0.2f,
                    RarityBadge = "[COMMON]",
                    StatPrefix = "+",
                    StatSuffix = "% HP",
                    StatValue = 80,
                    Icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsFolder}/icon_stim_05.png"),
                    EffectTint = new Color(0.36f, 0.96f, 0.62f, 1f)
                },
                ["ARM_06"] = new InventoryItemEntry
                {
                    DisplayCode = "ARM_06",
                    Name = "SUBDERMAL_TITANIUM",
                    Category = "ARMOR",
                    Description = "Ballistic weave plated directly beneath epidermis.",
                    WeightKg = 6.8f,
                    RarityBadge = "[HEAVY]",
                    StatPrefix = "+",
                    StatSuffix = " ARM",
                    StatValue = 320,
                    Icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsFolder}/icon_arm_06.png"),
                    EffectTint = new Color(0.84f, 0.88f, 0.94f, 1f)
                },
                ["EMP_07"] = new InventoryItemEntry
                {
                    DisplayCode = "EMP_07",
                    Name = "VOLT_GRENADE_X",
                    Category = "ORDNANCE",
                    Description = "Disables robotic actuators and HUD overlays within 8m radius.",
                    WeightKg = 0.5f,
                    RarityBadge = "[TACTICAL]",
                    StatPrefix = "",
                    StatSuffix = " EMP",
                    StatValue = 450,
                    Icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsFolder}/icon_emp_07.png"),
                    EffectTint = new Color(0.38f, 0.68f, 1f, 1f)
                },
                ["KEY_08"] = new InventoryItemEntry
                {
                    DisplayCode = "KEY_08",
                    Name = "ARASAKA_AUTH_SHARD",
                    Category = "KEY_ITEM",
                    Description = "Biometric clearance token for orbital relay terminal.",
                    WeightKg = 0f,
                    RarityBadge = "[ENCRYPTED]",
                    StatPrefix = "LVL_",
                    StatSuffix = "",
                    StatValue = 5,
                    Icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsFolder}/icon_key_08.png"),
                    EffectTint = new Color(0.86f, 0.45f, 1f, 1f)
                }
            };

            SetPrivateField(asset, "_sharedIconMaterial", sharedMat);
            SetPrivateField(asset, "_entries", dict);
            EditorUtility.SetDirty(asset);
        }

        private static void SeedModalsCatalog()
        {
            var asset = LoadOrCreateAsset<ShowcaseModalsCatalog>($"{DataFolder}/ShowcaseModalsCatalog.asset");
            var presets = new Dictionary<string, ModalPresetEntry>(StringComparer.Ordinal)
            {
                ["PopupIntercept"] = new ModalPresetEntry
                {
                    Title = "DANGER // POPUP_INTERCEPT",
                    Body = "This modal layer is non-destructively mounted over the active base window. Underlying reactive streams and lifecycle states remain preserved in memory."
                },
                ["MemoryPurge"] = new ModalPresetEntry
                {
                    Title = "CONFIRM // MEMORY_PURGE_0x04",
                    Body = "Verify zero-allocation pool flush before unmounting active SUIF container. Modal stack isolates user input until resolved."
                },
                ["OverlayPriority"] = new ModalPresetEntry
                {
                    Title = "SYSTEM_ALERT // OVERLAY_PRIORITY",
                    Body = "High-priority FUI notification injected at Z-Layer 999. Base window continues rendering beneath the scanline backdrop."
                }
            };

            SetPrivateField(asset, "_depthPrefix", "DEPTH: ");
            SetPrivateField(asset, "_presets", presets);
            EditorUtility.SetDirty(asset);
        }

        private static void SeedLifecycleCatalog()
        {
            var asset = LoadOrCreateAsset<ShowcaseLifecycleCatalog>($"{DataFolder}/ShowcaseLifecycleCatalog.asset");
            var bootLogs = new[]
            {
                new LifecycleBootEntry { Hour = 0, Minute = 0, Second = 2, Centisecond = 0, Stage = LifecycleStageId.Initialize, Message = "OnInitialize() -> Memory blocks pre-warmed" },
                new LifecycleBootEntry { Hour = 0, Minute = 0, Second = 5, Centisecond = 0, Stage = LifecycleStageId.Open, Message = "OnOpen()       -> View hierarchy attached to SUIF Root" },
                new LifecycleBootEntry { Hour = 0, Minute = 0, Second = 9, Centisecond = 0, Stage = LifecycleStageId.Show, Message = "OnShow()       -> Transition animation completed [ACTIVE]" }
            };

            var transitions = new Dictionary<LifecycleStageId, string>
            {
                [LifecycleStageId.Initialize] = "OnInitialize() -> State transition executed",
                [LifecycleStageId.Open] = "OnOpen() -> State transition executed",
                [LifecycleStageId.Show] = "OnShow() -> State transition executed",
                [LifecycleStageId.Hide] = "OnHide() -> State transition executed",
                [LifecycleStageId.Close] = "OnClose() -> State transition executed"
            };

            SetPrivateField(asset, "_maxLogs", 10);
            SetPrivateField(asset, "_initialLogs", bootLogs);
            SetPrivateField(asset, "_transitionMessages", transitions);
            EditorUtility.SetDirty(asset);
        }

        private static void SeedCounterCatalog()
        {
            var asset = LoadOrCreateAsset<ShowcaseCounterCatalog>($"{DataFolder}/ShowcaseCounterCatalog.asset");
            SetPrivateField(asset, "_initialValue", 42);
            SetPrivateField(asset, "_maxHistory", 7);
            SetPrivateField(asset, "_initialHistory", new[] { 38, 39, 40, 41, 42 });
            SetPrivateField(asset, "_valueFormat", "{0:D3}");
            EditorUtility.SetDirty(asset);
        }

        private static void SeedRecycledListCatalog()
        {
            var asset = LoadOrCreateAsset<ShowcaseRecycledListCatalog>($"{DataFolder}/ShowcaseRecycledListCatalog.asset");
            SetPrivateField(asset, "_defaultNodeCount", 18);
            SetPrivateField(asset, "_slotsPerPage", 6);
            SetPrivateField(asset, "_baseAddress", 0x00F410u);
            SetPrivateField(asset, "_baseLatencyMs", 0.12f);
            SetPrivateField(asset, "_latencyStepMs", 0.03f);
            SetPrivateField(asset, "_hotSwapLabel", "HOT_SWAP");
            SetPrivateField(asset, "_recycledLabel", "RECYCLED");
            SetPrivateField(asset, "_nodePoolPrefix", "NODE_");
            SetPrivateField(asset, "_addressPrefix", "MEM: 0x");
            EditorUtility.SetDirty(asset);
        }

        private static void SeedHubCatalog()
        {
            var asset = LoadOrCreateAsset<ShowcaseHubCatalog>($"{DataFolder}/ShowcaseHubCatalog.asset");
            var messages = new Dictionary<FutureSlotId, string>
            {
                [FutureSlotId.Future1] = "Future1 — Coming Soon",
                [FutureSlotId.Future2] = "Future2 — Coming Soon"
            };

            SetPrivateField(asset, "_futureSlotMessages", messages);
            EditorUtility.SetDirty(asset);
        }

        private static void SeedFrameCatalog()
        {
            var asset = LoadOrCreateAsset<ShowcaseFrameCatalog>($"{DataFolder}/ShowcaseFrameCatalog.asset");

            var modules = new Dictionary<ShowcaseModuleId, FrameModuleMetaEntry>
            {
                [ShowcaseModuleId.Standby] = new FrameModuleMetaEntry { NavNumber = 0, Title = "[ NO_ACTIVE_VIEW // IDLE ]", BaseReadout = "NONE // IDLE", ViewportSubBadge = "// STANDBY_BUFFER", FooterWindowName = "BASE_WINDOW" },
                [ShowcaseModuleId.Lifecycle] = new FrameModuleMetaEntry { NavNumber = 1, Title = "Basic Window Lifecycle", BaseReadout = "01_LIFECYCLE", ViewportSubBadge = "// LIFECYCLE_STATE_MACHINE", FooterWindowName = "LIFECYCLE_WINDOW" },
                [ShowcaseModuleId.Counter] = new FrameModuleMetaEntry { NavNumber = 2, Title = "MVVM & R3 Reactive Counter", BaseReadout = "02_R3_MVVM", ViewportSubBadge = "// REACTIVE_PROPERTY_STREAM", FooterWindowName = "COUNTER_WINDOW" },
                [ShowcaseModuleId.RecycledList] = new FrameModuleMetaEntry { NavNumber = 3, Title = "Virtualized Recycled List", BaseReadout = "03_RECYCLED_LIST", ViewportSubBadge = "// ZERO_ALLOC_SCROLL_POOL", FooterWindowName = "RECYCLED_LIST_WINDOW" },
                [ShowcaseModuleId.Modals] = new FrameModuleMetaEntry { NavNumber = 4, Title = "[ NO_ACTIVE_VIEW // IDLE ]", BaseReadout = "NONE // IDLE", ViewportSubBadge = "// STANDBY_BUFFER", FooterWindowName = "BASE_WINDOW" },
                [ShowcaseModuleId.Inventory] = new FrameModuleMetaEntry { NavNumber = 5, Title = "INVENTORY", BaseReadout = "05_INVENTORY", ViewportSubBadge = "// TACTICAL_GRID_STORAGE", FooterWindowName = "INVENTORY_WINDOW" },
                [ShowcaseModuleId.ThemeMatrix] = new FrameModuleMetaEntry { NavNumber = 6, Title = "Dynamic Theme Switcher", BaseReadout = "06_THEME_MATRIX", ViewportSubBadge = "// GLOBAL_SHADER_PALETTE", FooterWindowName = "THEME_MATRIX_WINDOW" }
            };

            var themes = new Dictionary<ShowcaseThemeId, FrameThemeEntry>
            {
                [ShowcaseThemeId.Mono] = new FrameThemeEntry { CssClass = "theme-mono", DisplayName = "MONO" },
                [ShowcaseThemeId.Cyan] = new FrameThemeEntry { CssClass = "theme-cyan", DisplayName = "CYAN" },
                [ShowcaseThemeId.Crimson] = new FrameThemeEntry { CssClass = "theme-crimson", DisplayName = "CRIMSON" },
                [ShowcaseThemeId.Amber] = new FrameThemeEntry { CssClass = "theme-amber", DisplayName = "AMBER" }
            };

            var copy = new FrameCopyEntry
            {
                OpenStateText = "open",
                ClosedStateText = "closed",
                CloseModalHint = "CLS // OVR",
                CloseWindowHint = "CLS // WIN",
                ModalMountedTelemetry = "MOUNTED [1]",
                ModalStandbyTelemetry = "STANDBY [0]",
                LayerTagPrefix = "LAYER_Z // ",
                LayerBaseModalSuffix = "_BASE + MODAL_999",
                LayerBaseSuffix = "_BASE_100",
                ViewportIdPrefix = "VIEWPORT_0",
                StandbyCoordsText = "BASE_STATE: STANDBY",
                ActiveCoordsText = "BASE_STATE: ACTIVE",
                OverlayCoordsBasePrefix = "BASE: ",
                OverlayCoordsSuffix = " // OVERLAY: MODALS_04",
                FooterOpenedPrefix = "OPENED // ",
                FooterClosedText = "CLOSED // BASE_WINDOW",
                FooterModalMountedText = "MOUNTED // MODAL_OVERLAY",
                FooterModalUnmountedText = "UNMOUNTED // MODAL_OVERLAY",
                FooterBenchmarkRunningText = "BENCHMARK // RECORDING",
                FooterBenchmarkDoneText = "BENCHMARK // COMPLETED",
                FooterReadyText = "STATE_SYNC // READY",
                BenchmarkActiveText = "TESTING...",
                BenchmarkIdleText = "RUN BENCHMARK",
                SpinnerGlyphs = new[] { "[|]", "[/]", "[-]", "[\\]" },
                LoadingPreloadingPrefix = "PRELOADING // ",
                LoadingCompletedPrefix = "READY // ",
                LoadingStandbyPrefix = "STANDBY // "
            };

            SetPrivateField(asset, "_modules", modules);
            SetPrivateField(asset, "_themes", themes);
            SetPrivateField(asset, "_copy", copy);
            EditorUtility.SetDirty(asset);
        }

        private static void SeedTahoeCatalog()
        {
            var asset = LoadOrCreateAsset<ShowcaseTahoeCatalog>($"{DataFolder}/ShowcaseTahoeCatalog.asset");

            var themes = new Dictionary<TahoeThemeId, TahoeThemeEntry>
            {
                [TahoeThemeId.Dark] = new TahoeThemeEntry { CssClass = "theme-tahoe-dark" },
                [TahoeThemeId.White] = new TahoeThemeEntry { CssClass = "theme-tahoe-white" },
                [TahoeThemeId.Indigo] = new TahoeThemeEntry { CssClass = "theme-tahoe-indigo" },
                [TahoeThemeId.Crimson] = new TahoeThemeEntry { CssClass = "theme-tahoe-crimson" }
            };

            var windows = new Dictionary<TahoeWindowId, TahoeWindowEntry>
            {
                [TahoeWindowId.Lifecycle] = new TahoeWindowEntry { HeaderTitle = "BASIC WINDOW LIFECYCLE", InitialOffset = new Vector2(20f, 18f), IconColor = new Color(0.22f, 0.74f, 0.97f, 1f) },
                [TahoeWindowId.Counter] = new TahoeWindowEntry { HeaderTitle = "MVVM & R3 REACTIVE COUNTER", InitialOffset = new Vector2(420f, 22f), IconColor = new Color(0.51f, 0.55f, 0.97f, 1f) },
                [TahoeWindowId.RecycledList] = new TahoeWindowEntry { HeaderTitle = "VIRTUALIZED RECYCLED LIST", InitialOffset = new Vector2(36f, 170f), IconColor = new Color(0.18f, 0.83f, 0.75f, 1f) },
                [TahoeWindowId.Modals] = new TahoeWindowEntry { HeaderTitle = "MODALS/POPUPS", InitialOffset = new Vector2(470f, 174f), IconColor = new Color(0.98f, 0.44f, 0.52f, 1f) },
                [TahoeWindowId.Inventory6] = new TahoeWindowEntry { HeaderTitle = "INVENTORY (6 ITEMS)", InitialOffset = new Vector2(72f, 290f), IconColor = new Color(0.98f, 0.75f, 0.14f, 1f) },
                [TahoeWindowId.Inventory100] = new TahoeWindowEntry { HeaderTitle = "INVENTORY (100 ITEMS)", InitialOffset = new Vector2(450f, 280f), IconColor = new Color(0.98f, 0.57f, 0.24f, 1f) },
                [TahoeWindowId.Themes] = new TahoeWindowEntry { HeaderTitle = "DYNAMIC THEME SWITCHER", InitialOffset = new Vector2(240f, 340f), IconColor = new Color(0.75f, 0.52f, 0.99f, 1f) }
            };

            var lifecycleLabels = new Dictionary<LifecycleStageId, string>
            {
                [LifecycleStageId.Initialize] = "OnInitialize()",
                [LifecycleStageId.Open] = "OnOpen()",
                [LifecycleStageId.Show] = "OnShow()",
                [LifecycleStageId.Hide] = "OnHide()",
                [LifecycleStageId.Close] = "OnClose()"
            };

            var copy = new TahoeCopyEntry
            {
                IdleStageHeader = "IDLE -> NONE",
                OpenStagePrefix = "OPEN -> ",
                BenchmarkRunningText = "Running Stress Benchmark...",
                BenchmarkCompleteText = "Benchmark Complete: 0 GC Alloc",
                EmptyIconColor = new Color(0.65f, 0.72f, 0.85f, 0.65f),
                RecycledRowCount = 60,
                Inv6SlotCount = 6,
                Inv100SlotCount = 100,
                Inv100TitlePrefix = "SUIF Module #",
                Inv100SlotPrefix = "Slot #",
                Inv100QtyPrefix = " · Qty x",
                Inv100Rarities = new[] { "Common", "Rare", "Epic", "Mythic" },
                ListRowTitlePrefix = "Recycled Row Item #",
                ListRowSlotPrefix = "VIEW_0"
            };

            SetPrivateField(asset, "_themes", themes);
            SetPrivateField(asset, "_windows", windows);
            SetPrivateField(asset, "_lifecycleLabels", lifecycleLabels);
            SetPrivateField(asset, "_copy", copy);
            EditorUtility.SetDirty(asset);
        }

        private static void SeedRetroCraneCatalog()
        {
            var asset = LoadOrCreateAsset<ShowcaseRetroCraneCatalog>($"{DataFolder}/ShowcaseRetroCraneCatalog.asset");
            var prompts = new Dictionary<CraneMoveAxis, ShowcaseRetroCraneCatalog.AxisPromptEntry>
            {
                [CraneMoveAxis.Up] = new ShowcaseRetroCraneCatalog.AxisPromptEntry
                {
                    AxisBadge = "AXIS Y +1.0 // ELEVATE",
                    Instruction = "ACTUATOR ELEVATE [+Y]\nVertical winch servo engaged. Hold to raise payload."
                },
                [CraneMoveAxis.Down] = new ShowcaseRetroCraneCatalog.AxisPromptEntry
                {
                    AxisBadge = "AXIS Y -1.0 // DESCEND",
                    Instruction = "ACTUATOR DESCEND [-Y]\nVertical winch servo engaged. Lowering suspended load."
                },
                [CraneMoveAxis.Left] = new ShowcaseRetroCraneCatalog.AxisPromptEntry
                {
                    AxisBadge = "AXIS X -1.0 // TRAVERSE L",
                    Instruction = "LATERAL SHIFT LEFT [-X]\nBridge carriage tracking along negative rail."
                },
                [CraneMoveAxis.Right] = new ShowcaseRetroCraneCatalog.AxisPromptEntry
                {
                    AxisBadge = "AXIS X +1.0 // TRAVERSE R",
                    Instruction = "LATERAL SHIFT RIGHT [+X]\nBridge carriage tracking along positive rail."
                }
            };

            SetPrivateField(asset, "_defaultInstruction", "There should be a description\nhere\nor\nan instruction");
            SetPrivateField(asset, "_readyBadge", "SYS // READY");
            SetPrivateField(asset, "_recalibratedBadge", "SYS // RECALIBRATED");
            SetPrivateField(asset, "_backButtonLabel", "<- BACK TO HUB");
            SetPrivateField(asset, "_sceneBadgeLabel", "3D SPATIAL LAB // SUIF MULTI-SURFACE");
            SetPrivateField(asset, "_sceneTitle", "RetroCrane3D");
            SetPrivateField(asset, "_sceneHint", "HOLD D-PAD OR WASD / ARROWS  |  R / SPACE TO RESET");
            SetPrivateField(asset, "_simulationsListTitle", "SIMULATIONS // LIST VIEW");
            SetPrivateField(asset, "_simulationsListEmptyLabel", "0 SIMULATIONS LOADED // EMPTY LIST VIEW");
            SetPrivateField(asset, "_simulationsListBadge", "SIM // LIST VIEW");
            SetPrivateField(asset, "_simulationsListInstruction", "SIMULATIONS LIST TOGGLED\nListView overlay ready for simulation presets.");
            SetPrivateField(asset, "_stage3DOpenBadge", "STAGE 3D // ACTIVE");
            SetPrivateField(asset, "_stage3DClosedBadge", "STAGE 3D // STANDBY");
            SetPrivateField(asset, "_stage3DClosedInstruction", "3D STAGE CLEARED\nClick the 3D stage button to cycle project views.");
            SetPrivateField(asset, "_axisPrompts", prompts);
            EditorUtility.SetDirty(asset);
        }
    }
}
