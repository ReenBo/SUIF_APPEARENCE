using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using global::R3;
using SUIF.API;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Frame;
using SUIF.Showcase.Hub;
using SUIF.Showcase.RetroCrane;
using SUIF.Showcase.Tahoe;
using SUIF.Showcase.Windows.Counter;
using SUIF.Showcase.Windows.Inventory;
using SUIF.Showcase.Windows.Lifecycle;
using SUIF.Showcase.Windows.Modals;
using SUIF.Showcase.Windows.RecycledList;
using SUIF.Showcase.Windows.ThemeMatrix;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace SUIF.Showcase.Services
{
    public interface IHubNavigationService : IDisposable
    {
        ReadOnlyReactiveProperty<HubScreenId> ActiveScreen { get; }
        ReadOnlyReactiveProperty<HubToastDto> ToastState { get; }
        Observable<HubStyleType> OnStyleSelected { get; }

        UniTask OpenHubAsync(CancellationToken ct = default);
        UniTask OpenStyleAsync(HubStyleType style, CancellationToken ct = default);
        UniTask ReturnToHubAsync(CancellationToken ct = default);
        void TriggerFutureSlot(FutureSlotId slot);
    }

    public sealed class HubNavigationService : IHubNavigationService, ITickable
    {
        private readonly IUIFlow _uiFlow;
        private readonly ILifecycleMonitorService _lifecycleService;
        private readonly ICounterService _counterService;
        private readonly IInventoryService _inventoryService;
        private readonly IRecycledListService _recycledListService;
        private readonly IModalStateService _modalService;
        private readonly ICraneManipulatorService _craneService;
        private readonly IRetroCraneStageService _stageService;
        private readonly IAdditiveSceneLoader _sceneLoader;

        private readonly ReactiveProperty<HubScreenId> _activeScreen = new(HubScreenId.Hub);
        private readonly ReactiveProperty<HubToastDto> _toastState = new(new HubToastDto(false, FutureSlotId.Future1, 0));
        private readonly Subject<HubStyleType> _onStyleSelected = new();

        private CancellationTokenSource _toastCts;
        private int _toastTriggerCounter;
        private bool _isTransitioning;
        private bool _tahoeLeasesAcquired;
        private bool _retroCraneLeaseAcquired;
        private bool _disposed;

        public ReadOnlyReactiveProperty<HubScreenId> ActiveScreen => _activeScreen;
        public ReadOnlyReactiveProperty<HubToastDto> ToastState => _toastState;
        public Observable<HubStyleType> OnStyleSelected => _onStyleSelected;

        public HubNavigationService(
            IUIFlow uiFlow,
            ILifecycleMonitorService lifecycleService = null,
            ICounterService counterService = null,
            IInventoryService inventoryService = null,
            IRecycledListService recycledListService = null,
            IModalStateService modalService = null,
            ICraneManipulatorService craneService = null,
            IAdditiveSceneLoader sceneLoader = null,
            IRetroCraneStageService stageService = null)
        {
            _uiFlow = uiFlow ?? throw new ArgumentNullException(nameof(uiFlow));
            _lifecycleService = lifecycleService;
            _counterService = counterService;
            _inventoryService = inventoryService;
            _recycledListService = recycledListService;
            _modalService = modalService;
            _craneService = craneService;
            _sceneLoader = sceneLoader;
            _stageService = stageService;
        }

        public async UniTask OpenHubAsync(CancellationToken ct = default)
        {
            if (_disposed)
            {
                return;
            }

            _activeScreen.Value = HubScreenId.Hub;
            await _uiFlow.OpenAsync<WelcomeHubView>(ct);
        }

        public async UniTask OpenStyleAsync(HubStyleType style, CancellationToken ct = default)
        {
            if (_disposed || _isTransitioning)
            {
                return;
            }

            _isTransitioning = true;
            try
            {
                _onStyleSelected.OnNext(style);
                HideToastImmediate();

                if (style == HubStyleType.CyberPunkStyle)
                {
                    await _uiFlow.OpenAsync<ShowcaseFrameView>(ct);
                    _uiFlow.Close<WelcomeHubView>();
                    _activeScreen.Value = HubScreenId.CyberPunkStyle;
                }
                else if (style == HubStyleType.RetroCrane3D)
                {
                    if (_craneService != null && !_retroCraneLeaseAcquired)
                    {
                        await _craneService.AcquireAsync(ct);
                        _retroCraneLeaseAcquired = true;
                    }

                    if (_sceneLoader != null)
                    {
                        await _sceneLoader.LoadAdditiveSceneAsync(Data.ShowcaseDataKeys.RetroCraneScene, ct);
                    }

                    await _uiFlow.OpenAsync<RetroCraneHudView>(ct);
                    _uiFlow.Close<WelcomeHubView>();
                    _activeScreen.Value = HubScreenId.RetroCrane3D;
                }
                else
                {
                    await AcquireTahoeServicesAsync(ct);
                    await _uiFlow.OpenAsync<MacOSTahoeView>(ct);
                    _uiFlow.Close<WelcomeHubView>();
                    _activeScreen.Value = HubScreenId.MacOSTahoe;
                }
            }
            finally
            {
                _isTransitioning = false;
            }
        }

        public async UniTask ReturnToHubAsync(CancellationToken ct = default)
        {
            if (_disposed || _isTransitioning || _activeScreen.Value == HubScreenId.Hub)
            {
                return;
            }

            _isTransitioning = true;
            try
            {
                CloseCyberPunkHierarchy();
                _uiFlow.Close<MacOSTahoeView>();
                if (_stageService != null)
                {
                    await _stageService.CloseAllAsync(ct);
                }
                _uiFlow.Close<RetroCraneHudView>();
                if (_sceneLoader != null && _sceneLoader.IsSceneLoaded)
                {
                    await _sceneLoader.UnloadAdditiveSceneAsync(ct);
                }
                if (_retroCraneLeaseAcquired)
                {
                    _retroCraneLeaseAcquired = false;
                    _craneService?.Release();
                }
                ReleaseTahoeServices();
                _activeScreen.Value = HubScreenId.Hub;
                await _uiFlow.OpenAsync<WelcomeHubView>(ct);
            }
            finally
            {
                _isTransitioning = false;
            }
        }

        public void TriggerFutureSlot(FutureSlotId slot)
        {
            if (_disposed)
            {
                return;
            }

            _toastCts?.Cancel();
            _toastCts?.Dispose();
            _toastCts = new CancellationTokenSource();

            _toastTriggerCounter++;
            _toastState.Value = new HubToastDto(true, slot, _toastTriggerCounter);
            AutoDismissToastAsync(slot, _toastTriggerCounter, _toastCts.Token).Forget();
        }

        private async UniTask AcquireTahoeServicesAsync(CancellationToken ct)
        {
            if (_tahoeLeasesAcquired)
            {
                return;
            }

            await UniTask.WhenAll(
                _lifecycleService != null ? _lifecycleService.AcquireAsync(ct) : UniTask.CompletedTask,
                _counterService != null ? _counterService.AcquireAsync(ct) : UniTask.CompletedTask,
                _inventoryService != null ? _inventoryService.AcquireAsync(ct) : UniTask.CompletedTask,
                _recycledListService != null ? _recycledListService.AcquireAsync(ct) : UniTask.CompletedTask,
                _modalService != null ? _modalService.AcquireAsync(ct) : UniTask.CompletedTask);

            _tahoeLeasesAcquired = true;
        }

        private void ReleaseTahoeServices()
        {
            if (!_tahoeLeasesAcquired)
            {
                return;
            }

            _tahoeLeasesAcquired = false;
            _lifecycleService?.Release();
            _counterService?.Release();
            _inventoryService?.Release();
            _recycledListService?.Release();
            _modalService?.Release();
        }

        private async UniTaskVoid AutoDismissToastAsync(FutureSlotId slot, int triggerId, CancellationToken ct)
        {
            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(2.2), cancellationToken: ct);
                if (!_disposed && _toastState.Value.TriggerId == triggerId)
                {
                    _toastState.Value = new HubToastDto(false, slot, triggerId);
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        private void HideToastImmediate()
        {
            _toastCts?.Cancel();
            var current = _toastState.Value;
            if (current.IsVisible)
            {
                _toastState.Value = new HubToastDto(false, current.Slot, current.TriggerId);
            }
        }

        private void CloseCyberPunkHierarchy()
        {
            _uiFlow.Close<ModalDialogView>();
            _uiFlow.Close<LifecycleWindowView>();
            _uiFlow.Close<ReactiveCounterView>();
            _uiFlow.Close<RecycledListWindowView>();
            _uiFlow.Close<InventoryWindowView>();
            _uiFlow.Close<ThemeMatrixWindowView>();
            _uiFlow.Close<ShowcaseFrameView>();
        }

        public void Tick()
        {
            if (_disposed || _isTransitioning || _activeScreen.Value == HubScreenId.Hub)
            {
                return;
            }

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                ReturnToHubAsync(CancellationToken.None).Forget();
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            ReleaseTahoeServices();
            _toastCts?.Cancel();
            _toastCts?.Dispose();
            _activeScreen.Dispose();
            _toastState.Dispose();
            _onStyleSelected.Dispose();
        }
    }
}
