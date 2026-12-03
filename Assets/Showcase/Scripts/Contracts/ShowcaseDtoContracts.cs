using SUIF.Common;
using UnityEngine;

namespace SUIF.Showcase.Contracts
{
    public enum ShowcaseThemeId : byte
    {
        Mono,
        Cyan,
        Crimson,
        Amber
    }

    public enum ShowcaseModuleId : byte
    {
        Standby,
        Lifecycle,
        Counter,
        RecycledList,
        Modals,
        Inventory,
        ThemeMatrix
    }

    public enum FrameActionStatus : byte
    {
        Ready,
        ModuleOpened,
        ModuleClosed,
        ModalMounted,
        ModalUnmounted,
        BenchmarkRunning,
        BenchmarkCompleted
    }

    public readonly struct ShowcaseThemeDto
    {
        public readonly ShowcaseThemeId Id;

        public ShowcaseThemeDto(ShowcaseThemeId id)
        {
            Id = id;
        }
    }

    public readonly struct FrameNavigationDto
    {
        public readonly ShowcaseModuleId ActiveModule;
        public readonly bool IsModalOpen;
        public readonly FrameActionStatus LastStatus;

        public FrameNavigationDto(ShowcaseModuleId activeModule, bool isModalOpen, FrameActionStatus lastStatus)
        {
            ActiveModule = activeModule;
            IsModalOpen = isModalOpen;
            LastStatus = lastStatus;
        }
    }

    public readonly struct FrameTelemetryDto
    {
        public readonly float Fps;
        public readonly long DrawCalls;
        public readonly long Batches;
        public readonly float MemoryMb;
        public readonly bool IsRecording;

        public FrameTelemetryDto(float fps, long drawCalls, long batches, float memoryMb, bool isRecording)
        {
            Fps = fps;
            DrawCalls = drawCalls;
            Batches = batches;
            MemoryMb = memoryMb;
            IsRecording = isRecording;
        }
    }

    public enum LifecycleStageId : byte
    {
        Initialize,
        Open,
        Show,
        Hide,
        Close
    }

    public readonly struct LifecycleLogEntryDto
    {
        public readonly int Hour;
        public readonly int Minute;
        public readonly int Second;
        public readonly int Centisecond;
        public readonly LifecycleStageId Stage;
        public readonly bool IsInitialBootEntry;
        public readonly string Message;

        public LifecycleLogEntryDto(
            int hour,
            int minute,
            int second,
            int centisecond,
            LifecycleStageId stage,
            string message,
            bool isInitialBootEntry = false)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
            Centisecond = centisecond;
            Stage = stage;
            Message = message;
            IsInitialBootEntry = isInitialBootEntry;
        }
    }

    public readonly struct LifecycleViewDto
    {
        public readonly LifecycleStageId CurrentStage;
        public readonly int LogCount;

        public LifecycleViewDto(LifecycleStageId currentStage, int logCount)
        {
            CurrentStage = currentStage;
            LogCount = logCount;
        }
    }

    public readonly struct LifecycleCatalogDto
    {
        public readonly int MaxLogs;
        public readonly LifecycleLogEntryDto[] InitialLogs;
        public readonly ReadOnlyCatalogCache<LifecycleStageId, string> TransitionMessages;

        public LifecycleCatalogDto(
            int maxLogs,
            LifecycleLogEntryDto[] initialLogs,
            ReadOnlyCatalogCache<LifecycleStageId, string> transitionMessages)
        {
            MaxLogs = maxLogs;
            InitialLogs = initialLogs;
            TransitionMessages = transitionMessages;
        }
    }

    public readonly struct CounterViewDto
    {
        public readonly int CurrentValue;
        public readonly int HistoryCount;

        public CounterViewDto(int currentValue, int historyCount)
        {
            CurrentValue = currentValue;
            HistoryCount = historyCount;
        }
    }

    public readonly struct CounterCatalogDto
    {
        public readonly int InitialValue;
        public readonly int MaxHistory;
        public readonly int[] InitialHistory;
        public readonly string ValueFormat;

        public CounterCatalogDto(int initialValue, int maxHistory, int[] initialHistory, string valueFormat)
        {
            InitialValue = initialValue;
            MaxHistory = maxHistory;
            InitialHistory = initialHistory;
            ValueFormat = valueFormat;
        }
    }

    public enum RecycledNodeStatus : byte
    {
        Recycled,
        HotSwap
    }

    public readonly struct RecycledNodeDto
    {
        public readonly int Index;
        public readonly byte PoolSlot;
        public readonly uint MemoryAddress;
        public readonly RecycledNodeStatus Status;
        public readonly float LatencyMs;

        public RecycledNodeDto(
            int index,
            byte poolSlot,
            uint memoryAddress,
            RecycledNodeStatus status,
            float latencyMs)
        {
            Index = index;
            PoolSlot = poolSlot;
            MemoryAddress = memoryAddress;
            Status = status;
            LatencyMs = latencyMs;
        }
    }

    public readonly struct RecycledListCatalogDto
    {
        public readonly int DefaultNodeCount;
        public readonly int SlotsPerPage;
        public readonly uint BaseAddress;
        public readonly float BaseLatencyMs;
        public readonly float LatencyStepMs;
        public readonly string HotSwapLabel;
        public readonly string RecycledLabel;
        public readonly string NodePoolPrefix;
        public readonly string AddressPrefix;

        public RecycledListCatalogDto(
            int defaultNodeCount,
            int slotsPerPage,
            uint baseAddress,
            float baseLatencyMs,
            float latencyStepMs,
            string hotSwapLabel,
            string recycledLabel,
            string nodePoolPrefix,
            string addressPrefix)
        {
            DefaultNodeCount = defaultNodeCount;
            SlotsPerPage = slotsPerPage;
            BaseAddress = baseAddress;
            BaseLatencyMs = baseLatencyMs;
            LatencyStepMs = latencyStepMs;
            HotSwapLabel = hotSwapLabel;
            RecycledLabel = recycledLabel;
            NodePoolPrefix = nodePoolPrefix;
            AddressPrefix = addressPrefix;
        }
    }

    public readonly struct ModalPresetDto
    {
        public readonly string Id;
        public readonly string Title;
        public readonly string Body;

        public ModalPresetDto(string id, string title, string body)
        {
            Id = id;
            Title = title;
            Body = body;
        }
    }

    public readonly struct ModalsCatalogDto
    {
        public readonly string DepthPrefix;
        public readonly ReadOnlyCatalogCache<string, ModalPresetDto> Presets;

        public ModalsCatalogDto(string depthPrefix, ReadOnlyCatalogCache<string, ModalPresetDto> presets)
        {
            DepthPrefix = depthPrefix;
            Presets = presets;
        }
    }

    public readonly struct ModalViewDto
    {
        public readonly int Depth;
        public readonly int PresetIndex;
        public readonly ModalPresetDto ActivePreset;

        public ModalViewDto(int depth, int presetIndex, ModalPresetDto activePreset)
        {
            Depth = depth;
            PresetIndex = presetIndex;
            ActivePreset = activePreset;
        }
    }

    public readonly struct InventoryItemDto
    {
        public readonly string Id;
        public readonly string DisplayCode;
        public readonly string Name;
        public readonly string Category;
        public readonly string Description;
        public readonly float WeightKg;
        public readonly string RarityBadge;
        public readonly string StatPrefix;
        public readonly string StatSuffix;
        public readonly int StatValue;
        public readonly Sprite Icon;
        public readonly Color EffectTint;

        public InventoryItemDto(
            string id,
            string displayCode,
            string name,
            string category,
            string description,
            float weightKg,
            string rarityBadge,
            string statPrefix,
            string statSuffix,
            int statValue,
            Sprite icon,
            Color effectTint)
        {
            Id = id;
            DisplayCode = displayCode;
            Name = name;
            Category = category;
            Description = description;
            WeightKg = weightKg;
            RarityBadge = rarityBadge;
            StatPrefix = statPrefix;
            StatSuffix = statSuffix;
            StatValue = statValue;
            Icon = icon;
            EffectTint = effectTint;
        }
    }

    public readonly struct InventoryCatalogDto
    {
        public readonly ReadOnlyCatalogCache<string, InventoryItemDto> Items;
        public readonly Material SharedIconMaterial;
        public readonly float TotalWeightKg;

        public InventoryCatalogDto(
            ReadOnlyCatalogCache<string, InventoryItemDto> items,
            Material sharedIconMaterial,
            float totalWeightKg)
        {
            Items = items;
            SharedIconMaterial = sharedIconMaterial;
            TotalWeightKg = totalWeightKg;
        }
    }

    public readonly struct InventoryViewDto
    {
        public readonly int SelectedIndex;
        public readonly float TotalWeightKg;

        public InventoryViewDto(int selectedIndex, float totalWeightKg)
        {
            SelectedIndex = selectedIndex;
            TotalWeightKg = totalWeightKg;
        }
    }

    public readonly struct ThemeMatrixViewDto
    {
        public readonly ShowcaseThemeId ActiveTheme;

        public ThemeMatrixViewDto(ShowcaseThemeId activeTheme)
        {
            ActiveTheme = activeTheme;
        }
    }

    public enum LoadingPhase : byte
    {
        Idle,
        Preloading,
        Completed
    }

    public readonly struct LoadingStateDto
    {
        public readonly LoadingPhase Phase;
        public readonly int CompletedTasks;
        public readonly int TotalTasks;
        public readonly int SpinnerStep;

        public LoadingStateDto(LoadingPhase phase, int completedTasks, int totalTasks, int spinnerStep)
        {
            Phase = phase;
            CompletedTasks = completedTasks;
            TotalTasks = totalTasks;
            SpinnerStep = spinnerStep;
        }
    }

    public enum HubStyleType : byte
    {
        CyberPunkStyle,
        MacOSTahoe,
        RetroCrane3D
    }

    public enum FutureSlotId : byte
    {
        Future1,
        Future2
    }

    public enum HubScreenId : byte
    {
        Hub,
        CyberPunkStyle,
        MacOSTahoe,
        RetroCrane3D
    }

    public readonly struct HubToastDto
    {
        public readonly bool IsVisible;
        public readonly FutureSlotId Slot;
        public readonly int TriggerId;

        public HubToastDto(bool isVisible, FutureSlotId slot, int triggerId)
        {
            IsVisible = isVisible;
            Slot = slot;
            TriggerId = triggerId;
        }
    }

    public readonly struct HubCatalogDto
    {
        public readonly ReadOnlyCatalogCache<FutureSlotId, string> FutureSlotMessages;

        public HubCatalogDto(ReadOnlyCatalogCache<FutureSlotId, string> futureSlotMessages)
        {
            FutureSlotMessages = futureSlotMessages;
        }
    }

    public readonly struct FrameModuleMetaDto
    {
        public readonly ShowcaseModuleId ModuleId;
        public readonly int NavNumber;
        public readonly string Title;
        public readonly string BaseReadout;
        public readonly string ViewportSubBadge;
        public readonly string FooterWindowName;

        public FrameModuleMetaDto(
            ShowcaseModuleId moduleId,
            int navNumber,
            string title,
            string baseReadout,
            string viewportSubBadge,
            string footerWindowName)
        {
            ModuleId = moduleId;
            NavNumber = navNumber;
            Title = title;
            BaseReadout = baseReadout;
            ViewportSubBadge = viewportSubBadge;
            FooterWindowName = footerWindowName;
        }
    }

    public readonly struct FrameThemeDto
    {
        public readonly ShowcaseThemeId ThemeId;
        public readonly string CssClass;
        public readonly string DisplayName;

        public FrameThemeDto(ShowcaseThemeId themeId, string cssClass, string displayName)
        {
            ThemeId = themeId;
            CssClass = cssClass;
            DisplayName = displayName;
        }
    }

    public readonly struct FrameCopyDto
    {
        public readonly string OpenStateText;
        public readonly string ClosedStateText;
        public readonly string CloseModalHint;
        public readonly string CloseWindowHint;
        public readonly string ModalMountedTelemetry;
        public readonly string ModalStandbyTelemetry;
        public readonly string LayerTagPrefix;
        public readonly string LayerBaseModalSuffix;
        public readonly string LayerBaseSuffix;
        public readonly string ViewportIdPrefix;
        public readonly string StandbyCoordsText;
        public readonly string ActiveCoordsText;
        public readonly string OverlayCoordsBasePrefix;
        public readonly string OverlayCoordsSuffix;
        public readonly string FooterOpenedPrefix;
        public readonly string FooterClosedText;
        public readonly string FooterModalMountedText;
        public readonly string FooterModalUnmountedText;
        public readonly string FooterBenchmarkRunningText;
        public readonly string FooterBenchmarkDoneText;
        public readonly string FooterReadyText;
        public readonly string BenchmarkActiveText;
        public readonly string BenchmarkIdleText;
        public readonly string[] SpinnerGlyphs;
        public readonly string LoadingPreloadingPrefix;
        public readonly string LoadingCompletedPrefix;
        public readonly string LoadingStandbyPrefix;

        public FrameCopyDto(
            string openStateText,
            string closedStateText,
            string closeModalHint,
            string closeWindowHint,
            string modalMountedTelemetry,
            string modalStandbyTelemetry,
            string layerTagPrefix,
            string layerBaseModalSuffix,
            string layerBaseSuffix,
            string viewportIdPrefix,
            string standbyCoordsText,
            string activeCoordsText,
            string overlayCoordsBasePrefix,
            string overlayCoordsSuffix,
            string footerOpenedPrefix,
            string footerClosedText,
            string footerModalMountedText,
            string footerModalUnmountedText,
            string footerBenchmarkRunningText,
            string footerBenchmarkDoneText,
            string footerReadyText,
            string benchmarkActiveText,
            string benchmarkIdleText,
            string[] spinnerGlyphs,
            string loadingPreloadingPrefix,
            string loadingCompletedPrefix,
            string loadingStandbyPrefix)
        {
            OpenStateText = openStateText;
            ClosedStateText = closedStateText;
            CloseModalHint = closeModalHint;
            CloseWindowHint = closeWindowHint;
            ModalMountedTelemetry = modalMountedTelemetry;
            ModalStandbyTelemetry = modalStandbyTelemetry;
            LayerTagPrefix = layerTagPrefix;
            LayerBaseModalSuffix = layerBaseModalSuffix;
            LayerBaseSuffix = layerBaseSuffix;
            ViewportIdPrefix = viewportIdPrefix;
            StandbyCoordsText = standbyCoordsText;
            ActiveCoordsText = activeCoordsText;
            OverlayCoordsBasePrefix = overlayCoordsBasePrefix;
            OverlayCoordsSuffix = overlayCoordsSuffix;
            FooterOpenedPrefix = footerOpenedPrefix;
            FooterClosedText = footerClosedText;
            FooterModalMountedText = footerModalMountedText;
            FooterModalUnmountedText = footerModalUnmountedText;
            FooterBenchmarkRunningText = footerBenchmarkRunningText;
            FooterBenchmarkDoneText = footerBenchmarkDoneText;
            FooterReadyText = footerReadyText;
            BenchmarkActiveText = benchmarkActiveText;
            BenchmarkIdleText = benchmarkIdleText;
            SpinnerGlyphs = spinnerGlyphs;
            LoadingPreloadingPrefix = loadingPreloadingPrefix;
            LoadingCompletedPrefix = loadingCompletedPrefix;
            LoadingStandbyPrefix = loadingStandbyPrefix;
        }
    }

    public readonly struct FrameCatalogDto
    {
        public readonly ReadOnlyCatalogCache<ShowcaseModuleId, FrameModuleMetaDto> Modules;
        public readonly ReadOnlyCatalogCache<ShowcaseThemeId, FrameThemeDto> Themes;
        public readonly FrameCopyDto Copy;

        public FrameCatalogDto(
            ReadOnlyCatalogCache<ShowcaseModuleId, FrameModuleMetaDto> modules,
            ReadOnlyCatalogCache<ShowcaseThemeId, FrameThemeDto> themes,
            FrameCopyDto copy)
        {
            Modules = modules;
            Themes = themes;
            Copy = copy;
        }
    }

    public enum TahoeThemeId : byte
    {
        Dark,
        White,
        Indigo,
        Crimson
    }

    public enum TahoeWindowId : byte
    {
        Lifecycle = 0,
        Counter = 1,
        RecycledList = 2,
        Modals = 3,
        Inventory6 = 4,
        Inventory100 = 5,
        Themes = 6
    }

    public readonly struct TahoeThemeDto
    {
        public readonly TahoeThemeId ThemeId;
        public readonly string CssClass;

        public TahoeThemeDto(TahoeThemeId themeId, string cssClass)
        {
            ThemeId = themeId;
            CssClass = cssClass;
        }
    }

    public readonly struct TahoeWindowDto
    {
        public readonly TahoeWindowId WindowId;
        public readonly string HeaderTitle;
        public readonly Vector2 InitialOffset;
        public readonly Color IconColor;

        public TahoeWindowDto(TahoeWindowId windowId, string headerTitle, Vector2 initialOffset, Color iconColor)
        {
            WindowId = windowId;
            HeaderTitle = headerTitle;
            InitialOffset = initialOffset;
            IconColor = iconColor;
        }
    }

    public readonly struct TahoeCopyDto
    {
        public readonly string IdleStageHeader;
        public readonly string OpenStagePrefix;
        public readonly string BenchmarkRunningText;
        public readonly string BenchmarkCompleteText;
        public readonly Color EmptyIconColor;
        public readonly int RecycledRowCount;
        public readonly int Inv6SlotCount;
        public readonly int Inv100SlotCount;
        public readonly string Inv100TitlePrefix;
        public readonly string Inv100SlotPrefix;
        public readonly string Inv100QtyPrefix;
        public readonly string[] Inv100Rarities;
        public readonly string ListRowTitlePrefix;
        public readonly string ListRowSlotPrefix;

        public TahoeCopyDto(
            string idleStageHeader,
            string openStagePrefix,
            string benchmarkRunningText,
            string benchmarkCompleteText,
            Color emptyIconColor,
            int recycledRowCount,
            int inv6SlotCount,
            int inv100SlotCount,
            string inv100TitlePrefix,
            string inv100SlotPrefix,
            string inv100QtyPrefix,
            string[] inv100Rarities,
            string listRowTitlePrefix,
            string listRowSlotPrefix)
        {
            IdleStageHeader = idleStageHeader;
            OpenStagePrefix = openStagePrefix;
            BenchmarkRunningText = benchmarkRunningText;
            BenchmarkCompleteText = benchmarkCompleteText;
            EmptyIconColor = emptyIconColor;
            RecycledRowCount = recycledRowCount;
            Inv6SlotCount = inv6SlotCount;
            Inv100SlotCount = inv100SlotCount;
            Inv100TitlePrefix = inv100TitlePrefix;
            Inv100SlotPrefix = inv100SlotPrefix;
            Inv100QtyPrefix = inv100QtyPrefix;
            Inv100Rarities = inv100Rarities;
            ListRowTitlePrefix = listRowTitlePrefix;
            ListRowSlotPrefix = listRowSlotPrefix;
        }
    }

    public readonly struct TahoeCatalogDto
    {
        public readonly ReadOnlyCatalogCache<TahoeThemeId, TahoeThemeDto> Themes;
        public readonly ReadOnlyCatalogCache<TahoeWindowId, TahoeWindowDto> Windows;
        public readonly ReadOnlyCatalogCache<LifecycleStageId, string> LifecycleLabels;
        public readonly TahoeCopyDto Copy;

        public TahoeCatalogDto(
            ReadOnlyCatalogCache<TahoeThemeId, TahoeThemeDto> themes,
            ReadOnlyCatalogCache<TahoeWindowId, TahoeWindowDto> windows,
            ReadOnlyCatalogCache<LifecycleStageId, string> lifecycleLabels,
            TahoeCopyDto copy)
        {
            Themes = themes;
            Windows = windows;
            LifecycleLabels = lifecycleLabels;
            Copy = copy;
        }
    }

    public readonly struct TahoeDesktopStateDto
    {
        public readonly TahoeThemeId Theme;
        public readonly bool HasFocusedWindow;
        public readonly TahoeWindowId FocusedWindow;
        public readonly int OpenMask;
        public readonly bool IsModalSheetOpen;
        public readonly bool IsBenchmarkRunning;
        public readonly bool IsBenchmarkCompleted;
        public readonly int Inventory100SelectedIndex;
        public readonly int ListScrollStep;
        public readonly int Inv100ScrollStep;

        public TahoeDesktopStateDto(
            TahoeThemeId theme,
            bool hasFocusedWindow,
            TahoeWindowId focusedWindow,
            int openMask,
            bool isModalSheetOpen,
            bool isBenchmarkRunning,
            bool isBenchmarkCompleted,
            int inventory100SelectedIndex,
            int listScrollStep,
            int inv100ScrollStep)
        {
            Theme = theme;
            HasFocusedWindow = hasFocusedWindow;
            FocusedWindow = focusedWindow;
            OpenMask = openMask;
            IsModalSheetOpen = isModalSheetOpen;
            IsBenchmarkRunning = isBenchmarkRunning;
            IsBenchmarkCompleted = isBenchmarkCompleted;
            Inventory100SelectedIndex = inventory100SelectedIndex;
            ListScrollStep = listScrollStep;
            Inv100ScrollStep = inv100ScrollStep;
        }

        public bool IsWindowOpen(TahoeWindowId windowId)
        {
            return (OpenMask & (1 << (int)windowId)) != 0;
        }
    }
}
