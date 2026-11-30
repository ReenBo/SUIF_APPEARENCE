using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using global::R3;
using SUIF.API;
using SUIF.Base;
using SUIF.Showcase.Benchmark;
using SUIF.Showcase.Common;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Formatting;
using SUIF.Showcase.Services;
using SUIF.Showcase.Windows.Counter;
using SUIF.Showcase.Windows.Inventory;
using SUIF.Showcase.Windows.Lifecycle;
using SUIF.Showcase.Windows.Modals;
using SUIF.Showcase.Windows.RecycledList;
using SUIF.Showcase.Windows.ThemeMatrix;

namespace SUIF.Showcase.Frame
{
    public sealed class ShowcaseFrameViewModel : BaseViewModel
    {
        private readonly IUIFlow _uiFlow;
        private readonly ShowcaseThemeService _themeService;
        private readonly BenchmarkTelemetryService _telemetryService;
        private readonly IHubNavigationService _hubNavigation;
        private readonly ILifecycleMonitorService _lifecycleService;
        private readonly ICounterService _counterService;
        private readonly IRecycledListService _recycledListService;
        private readonly IInventoryService _inventoryService;
        private readonly IModalStateService _modalService;

        private readonly Subject<Unit> _benchmarkRequestedSubject = new();
        private readonly ReactiveProperty<FrameTelemetryDto> _fallbackTelemetry =
            new(new FrameTelemetryDto(60f, 0, 0, 0f, false));

        private ShowcaseModuleId? _acquiredBaseModule;
        private bool _acquiredModal;
        private int _baseTransitionSerial;
        private int _modalTransitionSerial;

        public ReactiveProperty<FrameNavigationDto> Navigation { get; } =
            new(new FrameNavigationDto(ShowcaseModuleId.Standby, false, FrameActionStatus.Ready));

        public IShowcaseTextFormatter Formatter { get; }
        public ReadOnlyReactiveProperty<ShowcaseThemeDto> CurrentTheme => _themeService.CurrentTheme;
        public ReadOnlyReactiveProperty<FrameTelemetryDto> Telemetry =>
            _telemetryService != null ? _telemetryService.Telemetry : _fallbackTelemetry;
        public Observable<Unit> BenchmarkRequested => _benchmarkRequestedSubject;

        public ShowcaseFrameViewModel(
            IUIFlow uiFlow,
            ShowcaseThemeService themeService,
            IShowcaseTextFormatter formatter,
            BenchmarkTelemetryService telemetryService = null,
            IHubNavigationService hubNavigation = null,
            ILifecycleMonitorService lifecycleService = null,
            ICounterService counterService = null,
            IRecycledListService recycledListService = null,
            IInventoryService inventoryService = null,
            IModalStateService modalService = null)
        {
            _uiFlow = uiFlow ?? throw new ArgumentNullException(nameof(uiFlow));
            _themeService = themeService ?? throw new ArgumentNullException(nameof(themeService));
            Formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
            _telemetryService = telemetryService;
            _hubNavigation = hubNavigation;
            _lifecycleService = lifecycleService;
            _counterService = counterService;
            _recycledListService = recycledListService;
            _inventoryService = inventoryService;
            _modalService = modalService;

            AddDisposable(Navigation);
            AddDisposable(_benchmarkRequestedSubject);
            AddDisposable(_fallbackTelemetry);

            if (_hubNavigation != null)
            {
                AddDisposable(_hubNavigation.ActiveScreen.Subscribe(OnHubScreenChanged));
            }
        }

        private void OnHubScreenChanged(HubScreenId screen)
        {
            if (screen == HubScreenId.CyberPunkStyle)
            {
                if (Navigation.Value.ActiveModule == ShowcaseModuleId.Standby)
                {
                    OpenLifecycleWindow();
                }
            }
            else if (Navigation.Value.ActiveModule != ShowcaseModuleId.Standby || Navigation.Value.IsModalOpen)
            {
                ResetToStandby();
            }
        }

        public void ReturnToHub()
        {
            _hubNavigation?.ReturnToHubAsync(CancellationToken.None).Forget();
        }

        public void ResetToStandby()
        {
            _baseTransitionSerial++;
            _modalTransitionSerial++;

            if (Navigation.Value.IsModalOpen)
            {
                _uiFlow.Close<ModalDialogView>();
            }

            ReleaseModalLease();
            CloseAllBaseWindows();
            ReleaseAcquiredBaseModule();
            Navigation.Value = new FrameNavigationDto(ShowcaseModuleId.Standby, false, FrameActionStatus.Ready);
        }

        public void TriggerBenchmark()
        {
            _benchmarkRequestedSubject.OnNext(Unit.Default);
        }

        public void OpenLifecycleWindow()
        {
            OpenBaseModuleAsync<LifecycleWindowView>(ShowcaseModuleId.Lifecycle).Forget();
        }

        public void OpenCounterWindow()
        {
            OpenBaseModuleAsync<ReactiveCounterView>(ShowcaseModuleId.Counter).Forget();
        }

        public void OpenRecycledListWindow()
        {
            OpenBaseModuleAsync<RecycledListWindowView>(ShowcaseModuleId.RecycledList).Forget();
        }

        public void OpenInventoryWindow()
        {
            OpenBaseModuleAsync<InventoryWindowView>(ShowcaseModuleId.Inventory).Forget();
        }

        public void OpenThemeMatrixWindow()
        {
            OpenBaseModuleAsync<ThemeMatrixWindowView>(ShowcaseModuleId.ThemeMatrix).Forget();
        }

        public void OpenModal()
        {
            if (Navigation.Value.IsModalOpen)
            {
                return;
            }

            OpenModalAsync().Forget();
        }

        public void ToggleModal()
        {
            var current = Navigation.Value;
            if (current.IsModalOpen)
            {
                CloseModal();
                return;
            }

            OpenModalAsync().Forget();
        }

        public void CloseModal()
        {
            _modalTransitionSerial++;
            var current = Navigation.Value;
            Navigation.Value = new FrameNavigationDto(current.ActiveModule, false, FrameActionStatus.ModalUnmounted);
            _uiFlow.Close<ModalDialogView>();
            ReleaseModalLease();
        }

        public void CloseBaseWindow()
        {
            _baseTransitionSerial++;
            var current = Navigation.Value;
            Navigation.Value = new FrameNavigationDto(ShowcaseModuleId.Standby, current.IsModalOpen, FrameActionStatus.ModuleClosed);
            CloseAllBaseWindows();
            ReleaseAcquiredBaseModule();
        }

        public void CloseActiveWindow()
        {
            var current = Navigation.Value;
            if (current.IsModalOpen)
            {
                CloseModal();
                return;
            }

            CloseBaseWindow();
        }

        public void CloseAllBaseWindows()
        {
            _uiFlow.Close<LifecycleWindowView>();
            _uiFlow.Close<ReactiveCounterView>();
            _uiFlow.Close<RecycledListWindowView>();
            _uiFlow.Close<InventoryWindowView>();
            _uiFlow.Close<ThemeMatrixWindowView>();
        }

        public void SetModalState(bool isOpen)
        {
            var current = Navigation.Value;
            if (current.IsModalOpen == isOpen)
            {
                return;
            }

            Navigation.Value = new FrameNavigationDto(
                current.ActiveModule,
                isOpen,
                isOpen ? FrameActionStatus.ModalMounted : FrameActionStatus.ModalUnmounted);

            if (!isOpen)
            {
                ReleaseModalLease();
            }
        }

        public override void Dispose()
        {
            ReleaseModalLease();
            ReleaseAcquiredBaseModule();
            base.Dispose();
        }

        private async UniTaskVoid OpenBaseModuleAsync<TView>(ShowcaseModuleId module) where TView : class, IView
        {
            var current = Navigation.Value;
            if (current.ActiveModule == module)
            {
                return;
            }

            int serial = ++_baseTransitionSerial;
            CloseAllBaseWindows();
            ReleaseAcquiredBaseModule();
            Navigation.Value = new FrameNavigationDto(module, current.IsModalOpen, FrameActionStatus.ModuleOpened);

            var service = GetModuleService(module);
            if (service != null)
            {
                await service.AcquireAsync(CancellationToken.None);
                if (serial != _baseTransitionSerial)
                {
                    service.Release();
                    return;
                }

                _acquiredBaseModule = module;
            }

            await _uiFlow.OpenAsync<TView>(CancellationToken.None);
        }

        private async UniTaskVoid OpenModalAsync()
        {
            int serial = ++_modalTransitionSerial;
            var current = Navigation.Value;
            Navigation.Value = new FrameNavigationDto(current.ActiveModule, true, FrameActionStatus.ModalMounted);

            if (_modalService != null && !_acquiredModal)
            {
                await _modalService.AcquireAsync(CancellationToken.None);
                if (serial != _modalTransitionSerial)
                {
                    _modalService.Release();
                    return;
                }

                _acquiredModal = true;
            }

            await _uiFlow.OpenAsync<ModalDialogView>(CancellationToken.None);
        }

        private void ReleaseAcquiredBaseModule()
        {
            if (!_acquiredBaseModule.HasValue)
            {
                return;
            }

            var service = GetModuleService(_acquiredBaseModule.Value);
            _acquiredBaseModule = null;
            service?.Release();
        }

        private void ReleaseModalLease()
        {
            if (!_acquiredModal)
            {
                return;
            }

            _acquiredModal = false;
            _modalService?.Release();
        }

        private IShowcaseModuleService GetModuleService(ShowcaseModuleId module)
        {
            return module switch
            {
                ShowcaseModuleId.Lifecycle => _lifecycleService,
                ShowcaseModuleId.Counter => _counterService,
                ShowcaseModuleId.RecycledList => _recycledListService,
                ShowcaseModuleId.Inventory => _inventoryService,
                ShowcaseModuleId.Modals => _modalService,
                _ => null
            };
        }
    }
}
