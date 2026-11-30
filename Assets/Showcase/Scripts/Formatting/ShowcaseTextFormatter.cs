using System;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using SUIF.API;
using SUIF.Binding;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Data;

namespace SUIF.Showcase.Formatting
{
    public sealed class ShowcaseTextFormatter : IShowcaseTextFormatter
    {
        private readonly IDataProvider _dataProvider;

        private IDataLease<FrameCatalogDto> _frameLease;
        private IDataLease<HubCatalogDto> _hubLease;
        private IDataLease<TahoeCatalogDto> _tahoeLease;

        private FrameCatalogDto _frameCatalog;
        private HubCatalogDto _hubCatalog;
        private TahoeCatalogDto _tahoeCatalog;
        private ShowcaseThemeId[] _supportedThemes = Array.Empty<ShowcaseThemeId>();
        private bool _preloaded;

        public ShowcaseThemeId[] SupportedThemes => _supportedThemes;
        public TahoeCatalogDto TahoeCatalog => _tahoeCatalog;

        public FixedTextWriter<ShowcaseModuleId> ModuleTitle { get; }
        public FixedTextWriter<ShowcaseModuleId> ModuleBaseReadout { get; }
        public FixedTextWriter<ShowcaseModuleId> ViewportIdBadge { get; }
        public FixedTextWriter<ShowcaseModuleId> ViewportSubBadge { get; }
        public FixedTextWriter<FrameNavigationDto> FrameOpenState { get; }
        public FixedTextWriter<FrameNavigationDto> CloseButtonHint { get; }
        public FixedTextWriter<FrameNavigationDto> ModalTelemetry { get; }
        public FixedTextWriter<FrameNavigationDto> LayerTag { get; }
        public FixedTextWriter<FrameNavigationDto> ViewportCoords { get; }
        public FixedTextWriter<FrameNavigationDto> FooterStatus { get; }
        public FixedTextWriter<bool> BenchmarkButtonText { get; }
        public FixedTextWriter<FrameTelemetryDto> TelemetryFps { get; }
        public FixedTextWriter<FrameTelemetryDto> TelemetryDrawCalls { get; }
        public FixedTextWriter<LifecycleLogEntryDto> LifecycleLogEntry { get; }
        public FixedTextWriter<int> CounterValue { get; }
        public FixedTextWriter<int> RecycledNodeIndex { get; }
        public FixedTextWriter<float> RecycledNodeLatency { get; }
        public FixedTextWriter<float> InventoryWeight { get; }
        public FixedTextWriter<InventoryItemDto> InventoryStat { get; }
        public FixedTextWriter<int> LoadingSpinnerGlyph { get; }
        public FixedTextWriter<LoadingStateDto> LoadingStatus { get; }
        public FixedTextWriter<FutureSlotId> HubToastText { get; }
        public FixedTextWriter<TahoeDesktopStateDto> TahoeStageHeader { get; }
        public FixedTextWriter<FrameTelemetryDto> TahoeFpsReadout { get; }
        public FixedTextWriter<FrameTelemetryDto> TahoeDcReadout { get; }
        public FixedTextWriter<bool> TahoeBenchmarkBadge { get; }
        public FixedTextWriter<LifecycleStageId> TahoeLifecycleStage { get; }
        public FixedTextWriter<int> TahoeCounterValue { get; }
        public FixedTextWriter<int> TahoeInv100SlotCode { get; }
        public FixedTextWriter<int> TahoeInv100Title { get; }
        public FixedTextWriter<int> TahoeInv100Meta { get; }
        public FixedTextWriter<int> TahoeInv100Rarity { get; }
        public FixedTextWriter<int> TahoeListRowIndex { get; }
        public FixedTextWriter<int> TahoeListRowTitle { get; }
        public FixedTextWriter<int> TahoeListRowSlot { get; }

        public ShowcaseTextFormatter(IDataProvider dataProvider)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));

            ModuleTitle = WriteModuleTitle;
            ModuleBaseReadout = WriteModuleBaseReadout;
            ViewportIdBadge = WriteViewportIdBadge;
            ViewportSubBadge = WriteViewportSubBadge;
            FrameOpenState = WriteFrameOpenState;
            CloseButtonHint = WriteCloseButtonHint;
            ModalTelemetry = WriteModalTelemetry;
            LayerTag = WriteLayerTag;
            ViewportCoords = WriteViewportCoords;
            FooterStatus = WriteFooterStatus;
            BenchmarkButtonText = WriteBenchmarkButtonText;
            TelemetryFps = WriteTelemetryFps;
            TelemetryDrawCalls = WriteTelemetryDrawCalls;
            LifecycleLogEntry = WriteLifecycleLogEntry;
            CounterValue = WriteCounterValue;
            RecycledNodeIndex = WriteRecycledNodeIndex;
            RecycledNodeLatency = WriteRecycledNodeLatency;
            InventoryWeight = WriteInventoryWeight;
            InventoryStat = WriteInventoryStat;
            LoadingSpinnerGlyph = WriteLoadingSpinnerGlyph;
            LoadingStatus = WriteLoadingStatus;
            HubToastText = WriteHubToastText;
            TahoeStageHeader = WriteTahoeStageHeader;
            TahoeFpsReadout = WriteTahoeFpsReadout;
            TahoeDcReadout = WriteTahoeDcReadout;
            TahoeBenchmarkBadge = WriteTahoeBenchmarkBadge;
            TahoeLifecycleStage = WriteTahoeLifecycleStage;
            TahoeCounterValue = WriteTahoeCounterValue;
            TahoeInv100SlotCode = WriteTahoeInv100SlotCode;
            TahoeInv100Title = WriteTahoeInv100Title;
            TahoeInv100Meta = WriteTahoeInv100Meta;
            TahoeInv100Rarity = WriteTahoeInv100Rarity;
            TahoeListRowIndex = WriteTahoeListRowIndex;
            TahoeListRowTitle = WriteTahoeListRowTitle;
            TahoeListRowSlot = WriteTahoeListRowSlot;
        }

        public async UniTask PreloadAsync(CancellationToken ct = default)
        {
            if (_preloaded)
            {
                return;
            }

            var frameTask = _dataProvider.AcquireAsync<ShowcaseFrameCatalog, FrameCatalogDto>(
                ShowcaseDataKeys.FrameCatalog,
                DataRetentionMode.ReleaseSourceAfterExtract,
                ct);
            var hubTask = _dataProvider.AcquireAsync<ShowcaseHubCatalog, HubCatalogDto>(
                ShowcaseDataKeys.HubCatalog,
                DataRetentionMode.ReleaseSourceAfterExtract,
                ct);
            var tahoeTask = _dataProvider.AcquireAsync<ShowcaseTahoeCatalog, TahoeCatalogDto>(
                ShowcaseDataKeys.TahoeCatalog,
                DataRetentionMode.ReleaseSourceAfterExtract,
                ct);

            var (frameLease, hubLease, tahoeLease) = await UniTask.WhenAll(frameTask, hubTask, tahoeTask);

            _frameLease = frameLease;
            _hubLease = hubLease;
            _tahoeLease = tahoeLease;

            _frameCatalog = frameLease.Data;
            _hubCatalog = hubLease.Data;
            _tahoeCatalog = tahoeLease.Data;

            _supportedThemes = ExtractSupportedThemes(_frameCatalog);
            _preloaded = true;
        }

        private static ShowcaseThemeId[] ExtractSupportedThemes(FrameCatalogDto catalog)
        {
            if (catalog.Themes == null || catalog.Themes.Count == 0)
            {
                return Array.Empty<ShowcaseThemeId>();
            }

            var themes = new ShowcaseThemeId[catalog.Themes.Count];
            var span = catalog.Themes.AsSpan();
            for (int i = 0; i < span.Length; i++)
            {
                themes[i] = span[i].ThemeId;
            }

            return themes;
        }

        public string GetTahoeThemeCssClass(TahoeThemeId themeId)
        {
            if (_tahoeCatalog.Themes != null && _tahoeCatalog.Themes.TryGet(themeId, out var theme))
            {
                return theme.CssClass ?? string.Empty;
            }

            return string.Empty;
        }

        public string GetThemeCssClass(ShowcaseThemeId themeId)
        {
            if (_frameCatalog.Themes != null && _frameCatalog.Themes.TryGet(themeId, out var theme))
            {
                return theme.CssClass ?? string.Empty;
            }

            return string.Empty;
        }

        public int GetModuleNavNumber(ShowcaseModuleId module)
        {
            if (_frameCatalog.Modules != null && _frameCatalog.Modules.TryGet(module, out var meta))
            {
                return meta.NavNumber;
            }

            return 0;
        }

        public void WriteModuleTitle(ref Utf16ValueStringBuilder sb, ShowcaseModuleId module)
        {
            if (_frameCatalog.Modules != null && _frameCatalog.Modules.TryGet(module, out var meta))
            {
                sb.Append(meta.Title);
            }
        }

        public void WriteModuleBaseReadout(ref Utf16ValueStringBuilder sb, ShowcaseModuleId module)
        {
            if (_frameCatalog.Modules != null && _frameCatalog.Modules.TryGet(module, out var meta))
            {
                sb.Append(meta.BaseReadout);
            }
        }

        public void WriteViewportIdBadge(ref Utf16ValueStringBuilder sb, ShowcaseModuleId module)
        {
            sb.Append(_frameCatalog.Copy.ViewportIdPrefix);
            sb.Append(GetModuleNavNumber(module));
        }

        public void WriteViewportSubBadge(ref Utf16ValueStringBuilder sb, ShowcaseModuleId module)
        {
            if (_frameCatalog.Modules != null && _frameCatalog.Modules.TryGet(module, out var meta))
            {
                sb.Append(meta.ViewportSubBadge);
            }
        }

        public void WriteFrameOpenState(ref Utf16ValueStringBuilder sb, FrameNavigationDto dto)
        {
            bool isOpen = dto.ActiveModule != ShowcaseModuleId.Standby || dto.IsModalOpen;
            sb.Append(isOpen ? _frameCatalog.Copy.OpenStateText : _frameCatalog.Copy.ClosedStateText);
        }

        public void WriteCloseButtonHint(ref Utf16ValueStringBuilder sb, FrameNavigationDto dto)
        {
            sb.Append(dto.IsModalOpen ? _frameCatalog.Copy.CloseModalHint : _frameCatalog.Copy.CloseWindowHint);
        }

        public void WriteModalTelemetry(ref Utf16ValueStringBuilder sb, FrameNavigationDto dto)
        {
            sb.Append(dto.IsModalOpen ? _frameCatalog.Copy.ModalMountedTelemetry : _frameCatalog.Copy.ModalStandbyTelemetry);
        }

        public void WriteLayerTag(ref Utf16ValueStringBuilder sb, FrameNavigationDto dto)
        {
            sb.Append(_frameCatalog.Copy.LayerTagPrefix);
            sb.Append(GetModuleNavNumber(dto.ActiveModule));
            sb.Append(dto.IsModalOpen ? _frameCatalog.Copy.LayerBaseModalSuffix : _frameCatalog.Copy.LayerBaseSuffix);
        }

        public void WriteViewportCoords(ref Utf16ValueStringBuilder sb, FrameNavigationDto dto)
        {
            if (dto.IsModalOpen)
            {
                sb.Append(_frameCatalog.Copy.OverlayCoordsBasePrefix);
                sb.Append(GetModuleNavNumber(dto.ActiveModule));
                sb.Append(_frameCatalog.Copy.OverlayCoordsSuffix);
                return;
            }

            sb.Append(dto.ActiveModule == ShowcaseModuleId.Standby
                ? _frameCatalog.Copy.StandbyCoordsText
                : _frameCatalog.Copy.ActiveCoordsText);
        }

        public void WriteFooterStatus(ref Utf16ValueStringBuilder sb, FrameNavigationDto dto)
        {
            switch (dto.LastStatus)
            {
                case FrameActionStatus.ModuleOpened:
                    sb.Append(_frameCatalog.Copy.FooterOpenedPrefix);
                    if (_frameCatalog.Modules != null && _frameCatalog.Modules.TryGet(dto.ActiveModule, out var meta))
                    {
                        sb.Append(meta.FooterWindowName);
                    }
                    break;
                case FrameActionStatus.ModuleClosed:
                    sb.Append(_frameCatalog.Copy.FooterClosedText);
                    break;
                case FrameActionStatus.ModalMounted:
                case FrameActionStatus.ModalUnmounted:
                    sb.Append(dto.IsModalOpen
                        ? _frameCatalog.Copy.FooterModalMountedText
                        : _frameCatalog.Copy.FooterModalUnmountedText);
                    break;
                case FrameActionStatus.BenchmarkRunning:
                    sb.Append(_frameCatalog.Copy.FooterBenchmarkRunningText);
                    break;
                case FrameActionStatus.BenchmarkCompleted:
                    sb.Append(_frameCatalog.Copy.FooterBenchmarkDoneText);
                    break;
                default:
                    sb.Append(_frameCatalog.Copy.FooterReadyText);
                    break;
            }
        }

        public void WriteBenchmarkButtonText(ref Utf16ValueStringBuilder sb, bool isRecording)
        {
            sb.Append(isRecording ? _frameCatalog.Copy.BenchmarkActiveText : _frameCatalog.Copy.BenchmarkIdleText);
        }

        public void WriteTelemetryFps(ref Utf16ValueStringBuilder sb, FrameTelemetryDto dto)
        {
            sb.AppendFormat("{0:F1}", dto.Fps);
            sb.Append(" FPS");
        }

        public void WriteTelemetryDrawCalls(ref Utf16ValueStringBuilder sb, FrameTelemetryDto dto)
        {
            sb.Append('[');
            sb.Append(dto.DrawCalls);
            sb.Append(" DC]");
        }

        public void WriteLifecycleLogEntry(ref Utf16ValueStringBuilder sb, LifecycleLogEntryDto entry)
        {
            sb.Append("> [");
            AppendTwoDigits(ref sb, entry.Hour);
            sb.Append(':');
            AppendTwoDigits(ref sb, entry.Minute);
            sb.Append(entry.IsInitialBootEntry ? '.' : ':');
            AppendTwoDigits(ref sb, entry.Second);
            if (!entry.IsInitialBootEntry)
            {
                sb.Append('.');
                AppendTwoDigits(ref sb, entry.Centisecond);
            }
            sb.Append("] ");
            sb.Append(entry.Message);
        }

        public void WriteCounterValue(ref Utf16ValueStringBuilder sb, int value)
        {
            sb.AppendFormat("{0:D3}", value);
        }

        public void WriteRecycledNodeIndex(ref Utf16ValueStringBuilder sb, int index)
        {
            sb.Append('#');
            sb.AppendFormat("{0:D4}", index);
        }

        public void WriteRecycledNodeLatency(ref Utf16ValueStringBuilder sb, float latencyMs)
        {
            sb.AppendFormat("{0:F2}ms", latencyMs);
        }

        public void WriteInventoryWeight(ref Utf16ValueStringBuilder sb, float weightKg)
        {
            sb.AppendFormat("{0:F1} KG", weightKg);
        }

        public void WriteInventoryStat(ref Utf16ValueStringBuilder sb, InventoryItemDto item)
        {
            sb.Append(item.StatPrefix);
            sb.Append(item.StatValue);
            sb.Append(item.StatSuffix);
        }

        public void WriteLoadingSpinnerGlyph(ref Utf16ValueStringBuilder sb, int step)
        {
            var glyphs = _frameCatalog.Copy.SpinnerGlyphs;
            if (glyphs != null && glyphs.Length > 0)
            {
                int index = (step % glyphs.Length + glyphs.Length) % glyphs.Length;
                sb.Append(glyphs[index]);
                return;
            }

            sb.Append(step & 3);
        }

        public void WriteLoadingStatus(ref Utf16ValueStringBuilder sb, LoadingStateDto dto)
        {
            string prefix = dto.Phase switch
            {
                LoadingPhase.Preloading => _frameCatalog.Copy.LoadingPreloadingPrefix,
                LoadingPhase.Completed => _frameCatalog.Copy.LoadingCompletedPrefix,
                _ => _frameCatalog.Copy.LoadingStandbyPrefix
            };
            sb.Append(prefix);
            sb.Append(dto.CompletedTasks);
            sb.Append('/');
            sb.Append(dto.TotalTasks);
        }

        public void WriteHubToastText(ref Utf16ValueStringBuilder sb, FutureSlotId slot)
        {
            if (_hubCatalog.FutureSlotMessages != null && _hubCatalog.FutureSlotMessages.TryGet(slot, out var text))
            {
                sb.Append(text);
            }
        }

        public void WriteTahoeStageHeader(ref Utf16ValueStringBuilder sb, TahoeDesktopStateDto state)
        {
            if (!state.HasFocusedWindow)
            {
                sb.Append(_tahoeCatalog.Copy.IdleStageHeader);
                return;
            }

            sb.Append(_tahoeCatalog.Copy.OpenStagePrefix);
            if (_tahoeCatalog.Windows != null && _tahoeCatalog.Windows.TryGet(state.FocusedWindow, out var windowDto))
            {
                sb.Append(windowDto.HeaderTitle);
            }
        }

        public void WriteTahoeFpsReadout(ref Utf16ValueStringBuilder sb, FrameTelemetryDto dto)
        {
            sb.Append("FPS: ");
            sb.Append((int)dto.Fps);
        }

        public void WriteTahoeDcReadout(ref Utf16ValueStringBuilder sb, FrameTelemetryDto dto)
        {
            sb.Append("DC: ");
            sb.Append(dto.DrawCalls);
        }

        public void WriteTahoeBenchmarkBadge(ref Utf16ValueStringBuilder sb, bool isRunning)
        {
            sb.Append(isRunning ? _tahoeCatalog.Copy.BenchmarkRunningText : _tahoeCatalog.Copy.BenchmarkCompleteText);
        }

        public void WriteTahoeLifecycleStage(ref Utf16ValueStringBuilder sb, LifecycleStageId stage)
        {
            if (_tahoeCatalog.LifecycleLabels != null && _tahoeCatalog.LifecycleLabels.TryGet(stage, out var label))
            {
                sb.Append(label);
            }
        }

        public void WriteTahoeCounterValue(ref Utf16ValueStringBuilder sb, int value)
        {
            sb.Append(value);
        }

        public void WriteTahoeInv100SlotCode(ref Utf16ValueStringBuilder sb, int index)
        {
            sb.Append('#');
            AppendThreeDigits(ref sb, index + 1);
        }

        public void WriteTahoeInv100Title(ref Utf16ValueStringBuilder sb, int index)
        {
            sb.Append(_tahoeCatalog.Copy.Inv100TitlePrefix);
            AppendThreeDigits(ref sb, index + 1);
        }

        public void WriteTahoeInv100Meta(ref Utf16ValueStringBuilder sb, int index)
        {
            int qty = ((index * 3) % 64) + 1;
            sb.Append(_tahoeCatalog.Copy.Inv100SlotPrefix);
            AppendThreeDigits(ref sb, index + 1);
            sb.Append(_tahoeCatalog.Copy.Inv100QtyPrefix);
            sb.Append(qty);
        }

        public void WriteTahoeInv100Rarity(ref Utf16ValueStringBuilder sb, int index)
        {
            var rarities = _tahoeCatalog.Copy.Inv100Rarities;
            if (rarities == null || rarities.Length == 0)
            {
                return;
            }

            int tier = (index * 7 + 3) % rarities.Length;
            sb.Append(rarities[tier]);
        }

        public void WriteTahoeListRowIndex(ref Utf16ValueStringBuilder sb, int index)
        {
            sb.Append('#');
            AppendThreeDigits(ref sb, index + 1);
        }

        public void WriteTahoeListRowTitle(ref Utf16ValueStringBuilder sb, int index)
        {
            sb.Append(_tahoeCatalog.Copy.ListRowTitlePrefix);
            AppendThreeDigits(ref sb, index + 1);
        }

        public void WriteTahoeListRowSlot(ref Utf16ValueStringBuilder sb, int index)
        {
            sb.Append(_tahoeCatalog.Copy.ListRowSlotPrefix);
            sb.Append((index % 6) + 1);
        }

        private static void AppendTwoDigits(ref Utf16ValueStringBuilder sb, int value)
        {
            int clamped = value < 0 ? 0 : value % 100;
            sb.Append((char)('0' + clamped / 10));
            sb.Append((char)('0' + clamped % 10));
        }

        private static void AppendThreeDigits(ref Utf16ValueStringBuilder sb, int value)
        {
            int clamped = value < 0 ? 0 : value % 1000;
            sb.Append((char)('0' + clamped / 100));
            sb.Append((char)('0' + (clamped / 10) % 10));
            sb.Append((char)('0' + clamped % 10));
        }

        public void Dispose()
        {
            _frameLease?.Dispose();
            _hubLease?.Dispose();
            _tahoeLease?.Dispose();
            _frameLease = null;
            _hubLease = null;
            _tahoeLease = null;
            _frameCatalog = default;
            _hubCatalog = default;
            _tahoeCatalog = default;
            _supportedThemes = Array.Empty<ShowcaseThemeId>();
            _preloaded = false;
        }
    }
}
