using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using SUIF.API;
using SUIF.Binding;
using SUIF.Showcase.Common;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Data;
using SUIF.Showcase.Editor;
using SUIF.Showcase.Formatting;
using SUIF.Showcase.Frame;
using SUIF.Showcase.Services;
using SUIF.Showcase.Windows.Counter;
using SUIF.Showcase.Windows.Inventory;
using SUIF.Showcase.Windows.Lifecycle;
using SUIF.Showcase.Windows.Modals;
using SUIF.Showcase.Windows.RecycledList;

namespace SUIF.Showcase.Tests
{
    [TestFixture]
    public sealed class ShowcaseDtoContractsTests
    {
        private MockFlow _flow;
        private InMemoryTestDataProvider _dataProvider;
        private ShowcaseThemeService _themeService;
        private ShowcaseFrameViewModel _frameVm;
        private IShowcaseTextFormatter _formatter;

        [SetUp]
        public void SetUp()
        {
            _flow = new MockFlow();
            _dataProvider = InMemoryTestDataProvider.CreateFromProjectAssets();
            _themeService = new ShowcaseThemeService();
            _formatter = new ShowcaseTextFormatter(_dataProvider);
            _formatter.PreloadAsync().GetAwaiter().GetResult();
            _frameVm = new ShowcaseFrameViewModel(_flow, _themeService, _formatter);
        }

        [TearDown]
        public void TearDown()
        {
            _frameVm.Dispose();
            _formatter.Dispose();
            _themeService.Dispose();
            _dataProvider.Dispose();
        }

        [Test]
        public void AddressablesCatalogs_AllRequiredKeysAreRegistered()
        {
            Assert.DoesNotThrow(ShowcaseAddressablesDataTool.ValidateAll);
        }

        [Test]
        public void ThemeService_UpdatesTypedDtoAndCssClass()
        {
            Assert.That(_themeService.CurrentTheme.Value.Id, Is.EqualTo(ShowcaseThemeId.Mono));
            Assert.That(_formatter.GetThemeCssClass(_themeService.CurrentTheme.Value.Id), Is.EqualTo("theme-mono"));

            _themeService.ApplyTheme(ShowcaseThemeId.Crimson);

            Assert.That(_themeService.CurrentTheme.Value.Id, Is.EqualTo(ShowcaseThemeId.Crimson));
            Assert.That(_formatter.GetThemeCssClass(_themeService.CurrentTheme.Value.Id), Is.EqualTo("theme-crimson"));
        }

        [Test]
        public void FrameFormatter_WritesExpectedModuleTitlesAndTelemetryFromDto()
        {
            var dto = new FrameNavigationDto(ShowcaseModuleId.Inventory, true, FrameActionStatus.ModalMounted);
            var telemetry = new FrameTelemetryDto(457.3f, 2, 1, 128f, true);

            Assert.That(Format(dto.ActiveModule, _formatter.ModuleTitle), Is.EqualTo("INVENTORY"));
            Assert.That(Format(dto.ActiveModule, _formatter.ModuleBaseReadout), Is.EqualTo("05_INVENTORY"));
            Assert.That(Format(dto, _formatter.ModalTelemetry), Is.EqualTo("MOUNTED [1]"));
            Assert.That(Format(dto, _formatter.LayerTag), Is.EqualTo("LAYER_Z // 5_BASE + MODAL_999"));
            Assert.That(Format(dto, _formatter.FooterStatus), Is.EqualTo("MOUNTED // MODAL_OVERLAY"));
            Assert.That(Format(telemetry, _formatter.TelemetryDrawCalls), Is.EqualTo("[2 DC]"));
            Assert.That(Format(telemetry.IsRecording, _formatter.BenchmarkButtonText), Is.EqualTo("TESTING..."));
        }

        [Test]
        public void LifecycleViewModel_AcquiresDtoAndTriggersTypedStageEntries()
        {
            using var service = new LifecycleMonitorService(_dataProvider);
            service.AcquireAsync().GetAwaiter().GetResult();

            using var vm = new LifecycleWindowViewModel(_flow, _frameVm, service, _formatter);
            Assert.That(vm.State.CurrentValue.CurrentStage, Is.EqualTo(LifecycleStageId.Initialize));
            Assert.That(vm.State.CurrentValue.LogCount, Is.EqualTo(3));

            vm.TriggerStage(LifecycleStageId.Show);

            Assert.That(vm.State.CurrentValue.CurrentStage, Is.EqualTo(LifecycleStageId.Show));
            Assert.That(vm.State.CurrentValue.LogCount, Is.EqualTo(4));
            Assert.That(vm.LifecycleLogs[0].Stage, Is.EqualTo(LifecycleStageId.Show));
            Assert.That(vm.LifecycleLogs[0].IsInitialBootEntry, Is.False);

            var formatted = Format(vm.LifecycleLogs[0], _formatter.LifecycleLogEntry);
            Assert.That(formatted, Does.Contain("OnShow() -> State transition executed"));
        }

        [Test]
        public void CounterViewModel_AcquiresDtoAndEmitsZeroPaddedValue()
        {
            using var service = new CounterService(_dataProvider);
            service.AcquireAsync().GetAwaiter().GetResult();

            using var vm = new ReactiveCounterViewModel(_frameVm, service, _formatter);
            Assert.That(vm.State.CurrentValue.CurrentValue, Is.EqualTo(42));
            Assert.That(vm.State.CurrentValue.HistoryCount, Is.EqualTo(5));

            vm.UpdateCounter(10);

            Assert.That(vm.State.CurrentValue.CurrentValue, Is.EqualTo(52));
            Assert.That(vm.State.CurrentValue.HistoryCount, Is.EqualTo(6));
            Assert.That(Format(vm.State.CurrentValue.CurrentValue, _formatter.CounterValue), Is.EqualTo("052"));

            vm.ResetCounter();
            Assert.That(vm.State.CurrentValue.CurrentValue, Is.EqualTo(0));
            Assert.That(vm.State.CurrentValue.HistoryCount, Is.EqualTo(1));
        }

        [Test]
        public void ModalViewModel_CyclesCatalogPresetsAndDepthDto()
        {
            using var service = new ModalStateService(_dataProvider);
            service.AcquireAsync().GetAwaiter().GetResult();

            using var vm = new ModalDialogViewModel(_flow, _frameVm, service, _formatter);
            Assert.That(vm.State.CurrentValue.Depth, Is.EqualTo(1));
            Assert.That(vm.State.CurrentValue.ActivePreset.Id, Is.EqualTo("PopupIntercept"));

            vm.PushSubPopup();

            Assert.That(vm.State.CurrentValue.Depth, Is.EqualTo(2));
            Assert.That(vm.State.CurrentValue.ActivePreset.Id, Is.EqualTo("MemoryPurge"));
            Assert.That(vm.DepthPrefix, Is.EqualTo("DEPTH: "));
            Assert.That(vm.State.CurrentValue.ActivePreset.Title, Is.EqualTo("CONFIRM // MEMORY_PURGE_0x04"));
        }

        [Test]
        public void InventoryViewModel_LoadsIconsMaterialAndFormatsStatsFromDto()
        {
            using var service = new InventoryService(_dataProvider);
            service.AcquireAsync().GetAwaiter().GetResult();

            using var vm = new InventoryWindowViewModel(_flow, _frameVm, service, _formatter);
            Assert.That(_dataProvider.GetRefCount(ShowcaseDataKeys.InventoryCatalog), Is.EqualTo(1));
            Assert.That(vm.ItemCount, Is.EqualTo(8));
            Assert.That(vm.SharedIconMaterial, Is.Not.Null);
            Assert.That(vm.State.CurrentValue.SelectedIndex, Is.EqualTo(0));

            vm.SelectSlot(5);
            var item = vm.GetCurrentItem();

            Assert.That(vm.State.CurrentValue.SelectedIndex, Is.EqualTo(5));
            Assert.That(item.Id, Is.EqualTo("ARM_06"));
            Assert.That(item.DisplayCode, Is.EqualTo("ARM_06"));
            Assert.That(item.Name, Is.EqualTo("SUBDERMAL_TITANIUM"));
            Assert.That(item.RarityBadge, Is.EqualTo("[HEAVY]"));
            Assert.That(item.Icon, Is.Not.Null);
            Assert.That(Format(item, _formatter.InventoryStat), Is.EqualTo("+320 ARM"));

            service.Release();
            Assert.That(_dataProvider.GetRefCount(ShowcaseDataKeys.InventoryCatalog), Is.EqualTo(0));
            Assert.That(service.IsLoaded, Is.False);
        }

        [Test]
        public void InventoryService_RefCountsConcurrentAcquiresBeforeReleasingLease()
        {
            using var service = new InventoryService(_dataProvider);
            service.AcquireAsync().GetAwaiter().GetResult();
            service.AcquireAsync().GetAwaiter().GetResult();
            Assert.That(service.IsLoaded, Is.True);
            Assert.That(_dataProvider.GetRefCount(ShowcaseDataKeys.InventoryCatalog), Is.EqualTo(1));

            service.Release();
            Assert.That(service.IsLoaded, Is.True);
            Assert.That(_dataProvider.GetRefCount(ShowcaseDataKeys.InventoryCatalog), Is.EqualTo(1));

            service.Release();
            Assert.That(service.IsLoaded, Is.False);
            Assert.That(_dataProvider.GetRefCount(ShowcaseDataKeys.InventoryCatalog), Is.EqualTo(0));
        }

        [Test]
        public void RecycledNodes_UseCatalogDtoAndFormatValues()
        {
            using var service = new RecycledListService(_dataProvider);
            service.AcquireAsync().GetAwaiter().GetResult();

            using var vm = new RecycledListWindowViewModel(_frameVm, service, _formatter);
            var first = vm.Nodes[0];
            Assert.That(first.Status, Is.EqualTo(RecycledNodeStatus.HotSwap));
            Assert.That(vm.Catalog.HotSwapLabel, Is.EqualTo("HOT_SWAP"));
            Assert.That(vm.Catalog.NodePoolPrefix, Is.EqualTo("NODE_"));
            Assert.That(Format(first.Index, _formatter.RecycledNodeIndex), Is.EqualTo("#0001"));
            Assert.That(Format(first.LatencyMs, _formatter.RecycledNodeLatency), Does.EndWith("ms"));
        }

        [Test]
        public void ShowcaseDataLoader_PreloadsAllServicesInParallelAndTogglesSpinnerView()
        {
            var preloadables = new IShowcasePreloadable[] { _formatter };
            using var loader = new ShowcaseDataLoader(_flow, preloadables);

            Assert.That(loader.State.CurrentValue.Phase, Is.EqualTo(LoadingPhase.Idle));
            Assert.That(Format(loader.State.CurrentValue, _formatter.LoadingStatus), Is.EqualTo("STANDBY // 0/1"));

            loader.PreloadAllAsync().GetAwaiter().GetResult();

            Assert.That(loader.State.CurrentValue.Phase, Is.EqualTo(LoadingPhase.Completed));
            Assert.That(loader.State.CurrentValue.CompletedTasks, Is.EqualTo(1));
            Assert.That(loader.State.CurrentValue.TotalTasks, Is.EqualTo(1));
            Assert.That(_flow.Opened, Contains.Item(typeof(LoadingSpinnerView)));
            Assert.That(_flow.Closed, Contains.Item(typeof(LoadingSpinnerView)));
            Assert.That(Format(loader.State.CurrentValue, _formatter.LoadingStatus), Is.EqualTo("READY // 1/1"));
            Assert.That(Format(0, _formatter.LoadingSpinnerGlyph), Is.EqualTo("[|]"));
            Assert.That(Format(1, _formatter.LoadingSpinnerGlyph), Is.EqualTo("[/]"));
            Assert.That(Format(2, _formatter.LoadingSpinnerGlyph), Is.EqualTo("[-]"));
            Assert.That(Format(3, _formatter.LoadingSpinnerGlyph), Is.EqualTo("[\\]"));
        }

        private static string Format<TState>(TState state, FixedTextWriter<TState> writer)
        {
            var builder = ZString.CreateStringBuilder(true);
            try
            {
                writer(ref builder, state);
                return builder.ToString();
            }
            finally
            {
                builder.Dispose();
            }
        }

        private sealed class MockFlow : IUIFlow
        {
            public readonly List<Type> Opened = new();
            public readonly List<Type> Closed = new();

            public UniTask<TView> OpenAsync<TView>(CancellationToken ct = default) where TView : class, IView
            {
                Opened.Add(typeof(TView));
                return UniTask.FromResult<TView>(null);
            }

            public UniTask<TView> OpenAsync<TView>(IUISurface surface, CancellationToken ct = default) where TView : class, IView
            {
                return OpenAsync<TView>(ct);
            }

            public UniTask<TView> OpenAsync<TView>(string surfaceId, CancellationToken ct = default) where TView : class, IView
            {
                return OpenAsync<TView>(ct);
            }

            public UniTask<TView> OpenViewAsync<TView>(CancellationToken ct = default) where TView : class, IView
            {
                return OpenAsync<TView>(ct);
            }

            public void Close<TView>() where TView : class, IView
            {
                Closed.Add(typeof(TView));
            }

            public void Close<TView>(IUISurface surface) where TView : class, IView
            {
                Close<TView>();
            }

            public void Close<TView>(string surfaceId) where TView : class, IView
            {
                Close<TView>();
            }

            public UniTask CloseViewAsync<TView>(CancellationToken ct = default) where TView : class, IView
            {
                return UniTask.CompletedTask;
            }

            public void CloseSurface(IUISurface surface, bool destroy = false)
            {
            }

            public void CloseSurface(string surfaceId, bool destroy = false)
            {
            }

            public void CloseAll()
            {
            }
        }
    }
}
