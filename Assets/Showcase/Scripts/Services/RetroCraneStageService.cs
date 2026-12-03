using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SUIF.API;
using SUIF.Showcase.RetroCrane;
using SUIF.Showcase.Windows.Counter;
using SUIF.Showcase.Windows.Inventory;
using SUIF.Showcase.Windows.Lifecycle;
using SUIF.Showcase.Windows.Modals;
using SUIF.Showcase.Windows.RecycledList;
using SUIF.Showcase.Windows.ThemeMatrix;
using SUIF.ViewSystems;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Services
{
    public enum RetroCraneStageViewKind : byte
    {
        None = 0,
        Lifecycle = 1,
        Counter = 2,
        RecycledList = 3,
        Modals = 4,
        Inventory = 5,
        ThemeMatrix = 6
    }

    public interface IRetroCraneStageService : IDisposable
    {
        bool IsSimulationsListOpen { get; }
        RetroCraneStageViewKind CurrentStageView { get; }
        void RegisterStageSurface(WorldSpaceUISurface surface);
        void UnregisterStageSurface();
        UniTask ToggleSimulationsListAsync(CancellationToken ct = default);
        void CloseSimulationsList();
        UniTask CycleStageViewAsync(CancellationToken ct = default);
        void CloseStageView();
        UniTask CloseAllAsync(CancellationToken ct = default);
    }

    public sealed class RetroCraneStageService : IRetroCraneStageService
    {
        private static readonly RetroCraneStageViewKind[] StageCycle =
        {
            RetroCraneStageViewKind.Lifecycle,
            RetroCraneStageViewKind.Counter,
            RetroCraneStageViewKind.RecycledList,
            RetroCraneStageViewKind.Modals,
            RetroCraneStageViewKind.Inventory,
            RetroCraneStageViewKind.ThemeMatrix,
            RetroCraneStageViewKind.None
        };

        private readonly IUIFlow _uiFlow;
        private readonly ICraneManipulatorService _craneService;
        private readonly ILifecycleMonitorService _lifecycleService;
        private readonly ICounterService _counterService;
        private readonly IRecycledListService _recycledListService;
        private readonly IModalStateService _modalService;
        private readonly IInventoryService _inventoryService;

        private WorldSpaceUISurface _stageSurface;
        private IShowcaseModuleService _acquiredStageModule;
        private Button _boundCloseButton;
        private Button _boundModalCloseButton;
        private Button _boundModalDismissButton;
        private int _cycleIndex = -1;
        private bool _isTransitioning;

        public bool IsSimulationsListOpen { get; private set; }
        public RetroCraneStageViewKind CurrentStageView { get; private set; }

        public RetroCraneStageService(
            IUIFlow uiFlow,
            ICraneManipulatorService craneService,
            ILifecycleMonitorService lifecycleService = null,
            ICounterService counterService = null,
            IRecycledListService recycledListService = null,
            IModalStateService modalService = null,
            IInventoryService inventoryService = null)
        {
            _uiFlow = uiFlow ?? throw new ArgumentNullException(nameof(uiFlow));
            _craneService = craneService ?? throw new ArgumentNullException(nameof(craneService));
            _lifecycleService = lifecycleService;
            _counterService = counterService;
            _recycledListService = recycledListService;
            _modalService = modalService;
            _inventoryService = inventoryService;
        }

        public void RegisterStageSurface(WorldSpaceUISurface surface)
        {
            _stageSurface = surface;
            _cycleIndex = -1;
            CurrentStageView = RetroCraneStageViewKind.None;
            if (_stageSurface != null)
            {
                _stageSurface.gameObject.SetActive(false);
            }
        }

        public void UnregisterStageSurface()
        {
            ReleaseStageModule();
            _stageSurface = null;
            _cycleIndex = -1;
            CurrentStageView = RetroCraneStageViewKind.None;
        }

        public async UniTask ToggleSimulationsListAsync(CancellationToken ct = default)
        {
            if (IsSimulationsListOpen)
            {
                CloseSimulationsList();
                return;
            }

            await _uiFlow.OpenAsync<SimulationsListView>(ct);
            IsSimulationsListOpen = true;
            var catalog = _craneService.Catalog;
            _craneService.SetStatusMessage(catalog.SimulationsListBadge, catalog.SimulationsListInstruction);
        }

        public void CloseSimulationsList()
        {
            if (!IsSimulationsListOpen)
            {
                return;
            }

            _uiFlow.Close<SimulationsListView>();
            IsSimulationsListOpen = false;
        }

        public async UniTask CycleStageViewAsync(CancellationToken ct = default)
        {
            if (_isTransitioning || _stageSurface == null)
            {
                return;
            }

            _isTransitioning = true;
            try
            {
                _cycleIndex = (_cycleIndex + 1) % StageCycle.Length;
                var nextKind = StageCycle[_cycleIndex];
                await ShowStageViewAsync(nextKind, ct);
            }
            finally
            {
                _isTransitioning = false;
            }
        }

        public UniTask CloseAllAsync(CancellationToken ct = default)
        {
            CloseSimulationsList();
            CloseStageSurface();
            _cycleIndex = -1;
            return UniTask.CompletedTask;
        }

        public void CloseStageView()
        {
            CloseStageSurface();
            _cycleIndex = -1;
            var catalog = _craneService.Catalog;
            _craneService.SetStatusMessage(catalog.Stage3DClosedBadge, catalog.Stage3DClosedInstruction);
        }

        public void Dispose()
        {
            CloseSimulationsList();
            UnbindStageCloseButtons();
            ReleaseStageModule();
        }

        private async UniTask ShowStageViewAsync(RetroCraneStageViewKind kind, CancellationToken ct)
        {
            CloseStageSurface();

            if (kind == RetroCraneStageViewKind.None)
            {
                var catalog = _craneService.Catalog;
                _craneService.SetStatusMessage(catalog.Stage3DClosedBadge, catalog.Stage3DClosedInstruction);
                return;
            }

            _stageSurface.gameObject.SetActive(true);

            IView openedView = null;
            switch (kind)
            {
                case RetroCraneStageViewKind.Lifecycle:
                    await AcquireModuleAsync(_lifecycleService, ct);
                    openedView = await _uiFlow.OpenAsync<LifecycleWindowView>(_stageSurface, ct);
                    break;
                case RetroCraneStageViewKind.Counter:
                    await AcquireModuleAsync(_counterService, ct);
                    openedView = await _uiFlow.OpenAsync<ReactiveCounterView>(_stageSurface, ct);
                    break;
                case RetroCraneStageViewKind.RecycledList:
                    await AcquireModuleAsync(_recycledListService, ct);
                    openedView = await _uiFlow.OpenAsync<RecycledListWindowView>(_stageSurface, ct);
                    break;
                case RetroCraneStageViewKind.Modals:
                    await AcquireModuleAsync(_modalService, ct);
                    openedView = await _uiFlow.OpenAsync<ModalDialogView>(_stageSurface, ct);
                    break;
                case RetroCraneStageViewKind.Inventory:
                    await AcquireModuleAsync(_inventoryService, ct);
                    openedView = await _uiFlow.OpenAsync<InventoryWindowView>(_stageSurface, ct);
                    break;
                case RetroCraneStageViewKind.ThemeMatrix:
                    openedView = await _uiFlow.OpenAsync<ThemeMatrixWindowView>(_stageSurface, ct);
                    break;
            }

            if (openedView != null)
            {
                BindStageCloseButtons(openedView);
            }

            CurrentStageView = kind;
            var openBadge = _craneService.Catalog.Stage3DOpenBadge;
            _craneService.SetStatusMessage(openBadge, $"3D STAGE ACTIVE: {kind}\nRendered inside WorldSpace surface.");
        }

        private async UniTask AcquireModuleAsync(IShowcaseModuleService module, CancellationToken ct)
        {
            if (module == null)
            {
                return;
            }

            await module.AcquireAsync(ct);
            _acquiredStageModule = module;
        }

        private void CloseStageSurface()
        {
            UnbindStageCloseButtons();

            if (_stageSurface != null)
            {
                _uiFlow.CloseSurface(_stageSurface, true);
                _stageSurface.gameObject.SetActive(false);
            }

            ReleaseStageModule();
            CurrentStageView = RetroCraneStageViewKind.None;
        }

        private void ReleaseStageModule()
        {
            if (_acquiredStageModule != null)
            {
                _acquiredStageModule.Release();
                _acquiredStageModule = null;
            }
        }

        private void BindStageCloseButtons(IView view)
        {
            UnbindStageCloseButtons();

            var root = view?.VisualElement;
            if (root == null)
            {
                return;
            }

            _boundCloseButton = root.Q<Button>("btn-window-close");
            if (_boundCloseButton != null)
            {
                _boundCloseButton.style.display = DisplayStyle.Flex;
                _boundCloseButton.clicked += OnStageCloseClicked;
            }

            _boundModalCloseButton = root.Q<Button>("btn-modal-close");
            if (_boundModalCloseButton != null)
            {
                _boundModalCloseButton.clicked += OnStageCloseClicked;
            }

            _boundModalDismissButton = root.Q<Button>("btn-modal-dismiss");
            if (_boundModalDismissButton != null)
            {
                _boundModalDismissButton.clicked += OnStageCloseClicked;
            }
        }

        private void UnbindStageCloseButtons()
        {
            if (_boundCloseButton != null)
            {
                _boundCloseButton.clicked -= OnStageCloseClicked;
                _boundCloseButton = null;
            }

            if (_boundModalCloseButton != null)
            {
                _boundModalCloseButton.clicked -= OnStageCloseClicked;
                _boundModalCloseButton = null;
            }

            if (_boundModalDismissButton != null)
            {
                _boundModalDismissButton.clicked -= OnStageCloseClicked;
                _boundModalDismissButton = null;
            }
        }

        private void OnStageCloseClicked()
        {
            CloseStageView();
        }
    }
}
