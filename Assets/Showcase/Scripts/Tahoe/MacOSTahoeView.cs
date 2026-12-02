using SUIF.API;
using SUIF.Attributes;
using SUIF.Base;
using SUIF.Binding;
using SUIF.R3.Extensions;
using SUIF.Showcase.Common;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Hub;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Tahoe
{
    [UIView("MacOSTahoeView", UILayer.Screens)]
    public sealed class MacOSTahoeView : BaseView<MacOSTahoeViewModel>
    {
        private const string FocusClass = "is-focused";
        private const string OpenClass = "is-open";
        private const string ActiveClass = "is-active";
        private const string SelectedClass = "is-selected";
        private const int WindowCount = 7;

        [UQuery("btn-tahoe-back")] private Button _btnBack;
        [UQuery("btn-tahoe-open-all")] private Button _btnOpenAll;
        [UQuery("btn-tahoe-benchmark")] private Button _btnBenchmark;
        [UQuery("btn-tahoe-close-all")] private Button _btnCloseAll;
        [UQuery("tahoe-fps-label")] private Label _fpsLabel;
        [UQuery("tahoe-dc-label")] private Label _dcLabel;
        [UQuery("tahoe-stage-header")] private Label _stageHeader;
        [UQuery("tahoe-bench-badge")] private Label _benchBadge;
        [UQuery("tahoe-window-stage")] private VisualElement _windowStage;
        [UQuery("tahoe-empty-state")] private VisualElement _emptyState;
        [UQuery("tahoe-empty-icon")] private VisualElement _emptyIcon;

        [UQuery("tahoe-nav-lifecycle")] private Button _navLifecycle;
        [UQuery("tahoe-nav-counter")] private Button _navCounter;
        [UQuery("tahoe-nav-list")] private Button _navList;
        [UQuery("tahoe-nav-modals")] private Button _navModals;
        [UQuery("tahoe-nav-inv6")] private Button _navInv6;
        [UQuery("tahoe-nav-inv100")] private Button _navInv100;
        [UQuery("tahoe-nav-themes")] private Button _navThemes;

        [UQuery("tahoe-icon-lifecycle")] private VisualElement _iconLifecycle;
        [UQuery("tahoe-icon-counter")] private VisualElement _iconCounter;
        [UQuery("tahoe-icon-list")] private VisualElement _iconList;
        [UQuery("tahoe-icon-modals")] private VisualElement _iconModals;
        [UQuery("tahoe-icon-inv6")] private VisualElement _iconInv6;
        [UQuery("tahoe-icon-inv100")] private VisualElement _iconInv100;
        [UQuery("tahoe-icon-themes")] private VisualElement _iconThemes;

        [UQuery("tahoe-win-lifecycle")] private VisualElement _winLifecycle;
        [UQuery("tahoe-win-counter")] private VisualElement _winCounter;
        [UQuery("tahoe-win-list")] private VisualElement _winList;
        [UQuery("tahoe-win-modals")] private VisualElement _winModals;
        [UQuery("tahoe-win-inv6")] private VisualElement _winInv6;
        [UQuery("tahoe-win-inv100")] private VisualElement _winInv100;
        [UQuery("tahoe-win-themes")] private VisualElement _winThemes;

        [UQuery("tahoe-drag-lifecycle")] private VisualElement _dragLifecycle;
        [UQuery("tahoe-drag-counter")] private VisualElement _dragCounter;
        [UQuery("tahoe-drag-list")] private VisualElement _dragList;
        [UQuery("tahoe-drag-modals")] private VisualElement _dragModals;
        [UQuery("tahoe-drag-inv6")] private VisualElement _dragInv6;
        [UQuery("tahoe-drag-inv100")] private VisualElement _dragInv100;
        [UQuery("tahoe-drag-themes")] private VisualElement _dragThemes;

        [UQuery("tahoe-close-lifecycle")] private Button _closeLifecycle;
        [UQuery("tahoe-close-counter")] private Button _closeCounter;
        [UQuery("tahoe-close-list")] private Button _closeList;
        [UQuery("tahoe-close-modals")] private Button _closeModals;
        [UQuery("tahoe-close-inv6")] private Button _closeInv6;
        [UQuery("tahoe-close-inv100")] private Button _closeInv100;
        [UQuery("tahoe-close-themes")] private Button _closeThemes;

        [UQuery("tahoe-hook-init")] private Button _hookInit;
        [UQuery("tahoe-hook-open")] private Button _hookOpen;
        [UQuery("tahoe-hook-show")] private Button _hookShow;
        [UQuery("tahoe-hook-hide")] private Button _hookHide;
        [UQuery("tahoe-hook-close")] private Button _hookClose;
        [UQuery("tahoe-lifecycle-val")] private Label _lifecycleVal;

        [UQuery("tahoe-counter-val")] private Label _counterVal;
        [UQuery("tahoe-counter-dec")] private Button _counterDec;
        [UQuery("tahoe-counter-inc")] private Button _counterInc;
        [UQuery("tahoe-counter-reset")] private Button _counterReset;

        [UQuery("tahoe-list-shell")] private VisualElement _listShell;
        [UQuery("tahoe-list-viewport")] private VisualElement _listViewportEl;
        [UQuery("tahoe-list-track")] private VisualElement _listTrack;
        [UQuery("tahoe-list-thumb")] private VisualElement _listThumb;

        [UQuery("tahoe-modal-sheet")] private VisualElement _modalSheet;
        [UQuery("tahoe-modal-present")] private Button _modalPresent;
        [UQuery("tahoe-modal-dismiss")] private Button _modalDismiss;

        [UQuery("tahoe-inv6-grid")] private VisualElement _inv6Grid;
        [UQuery("tahoe-inv6-title")] private Label _inv6Title;
        [UQuery("tahoe-inv6-desc")] private Label _inv6Desc;
        [UQuery("tahoe-inv6-rarity")] private Label _inv6Rarity;

        [UQuery("tahoe-inv100-shell")] private VisualElement _inv100Shell;
        [UQuery("tahoe-inv100-viewport")] private VisualElement _inv100ViewportEl;
        [UQuery("tahoe-inv100-track")] private VisualElement _inv100Track;
        [UQuery("tahoe-inv100-thumb")] private VisualElement _inv100Thumb;
        [UQuery("tahoe-inv100-title")] private Label _inv100Title;
        [UQuery("tahoe-inv100-meta")] private Label _inv100Meta;
        [UQuery("tahoe-inv100-rarity")] private Label _inv100Rarity;

        [UQuery("tahoe-theme-dark")] private Button _themeDark;
        [UQuery("tahoe-theme-white")] private Button _themeWhite;
        [UQuery("tahoe-theme-indigo")] private Button _themeIndigo;
        [UQuery("tahoe-theme-crimson")] private Button _themeCrimson;

        private readonly VisualElement[] _windows = new VisualElement[WindowCount];
        private readonly VisualElement[] _dragHandles = new VisualElement[WindowCount];
        private readonly Button[] _navButtons = new Button[WindowCount];
        private Button[] _inv6Buttons = System.Array.Empty<Button>();

        private FixedTextSlotGroup _slotGroup;
        private FixedTextSlot _fpsSlot;
        private FixedTextSlot _dcSlot;
        private FixedTextSlot _stageHeaderSlot;
        private FixedTextSlot _benchBadgeSlot;
        private FixedTextSlot _lifecycleSlot;
        private FixedTextSlot _counterSlot;
        private FixedTextSlot _inv6TitleSlot;
        private FixedTextSlot _inv6DescSlot;
        private FixedTextSlot _inv6RaritySlot;
        private FixedTextSlot _inv100TitleSlot;
        private FixedTextSlot _inv100MetaSlot;
        private FixedTextSlot _inv100RaritySlot;

        private FloatingWindowDragController _dragController;
        private VirtualViewportController<RecycledRowSlot> _listViewport;
        private VirtualViewportController<Inv100Slot> _inv100Viewport;

        private int _lastOpenMask;
        private int _lastInv100Selected = -1;
        private TahoeThemeId _lastTheme = TahoeThemeId.Dark;
        private VisualElement _keyRoot;
        private System.Action _refreshThemeAction;
        private IVisualElementScheduledItem _themeRefreshSchedule;

        public MacOSTahoeView(VisualElement root) : base(root)
        {
        }

        protected override void Bind()
        {
            _slotGroup = new FixedTextSlotGroup(Binder);
            _refreshThemeAction = RefreshThemeTintedSlots;
            CacheWindowArrays();
            RegisterIcons();
            InitializeDragController();
            InitializeVirtualViewports();
            BuildInventory6Slots();

            if (_btnBack != null) Binder.Bind(_btnBack).ToClick(ViewModel.ReturnToHub);
            if (_btnOpenAll != null) Binder.Bind(_btnOpenAll).ToClick(ViewModel.OpenAllWindows);
            if (_btnBenchmark != null) Binder.Bind(_btnBenchmark).ToClick(ViewModel.RunBenchmark);
            if (_btnCloseAll != null) Binder.Bind(_btnCloseAll).ToClick(ViewModel.CloseAllWindows);

            BindNavigationButtons();
            BindWindowControls();
            RegisterFixedSlots();

            Binder.ToData(ViewModel.DesktopState, this, static (dto, view) => view.ApplyDesktopState(dto));
            Binder.ToData(ViewModel.LifecycleState, this, static (dto, view) => view.ApplyLifecycle(dto));
            Binder.ToData(ViewModel.CounterState, this, static (dto, view) => view.ApplyCounter(dto));
            Binder.ToData(ViewModel.Inventory6State, this, static (dto, view) => view.ApplyInv6(dto));
            Binder.ToData(ViewModel.Telemetry, this, static (dto, view) => view.ApplyTelemetry(dto));

            VisualElement.focusable = true;
            VisualElement.RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
            VisualElement.RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
        }

        public override void Show()
        {
            base.Show();
            VisualElement.Focus();
        }

        public override void Unbind()
        {
            CleanupCallbacks();
            base.Unbind();
        }

        public override void Dispose()
        {
            CleanupCallbacks();
            base.Dispose();
        }

        private void CleanupCallbacks()
        {
            _themeRefreshSchedule?.Pause();
            _themeRefreshSchedule = null;

            if (_keyRoot != null)
            {
                _keyRoot.UnregisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
                _keyRoot.UnregisterCallback<NavigationCancelEvent>(OnNavigationCancel, TrickleDown.TrickleDown);
                _keyRoot = null;
            }

            VisualElement.UnregisterCallback<AttachToPanelEvent>(OnAttachToPanel);
            VisualElement.UnregisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
        }

        private void CacheWindowArrays()
        {
            _windows[0] = _winLifecycle;
            _windows[1] = _winCounter;
            _windows[2] = _winList;
            _windows[3] = _winModals;
            _windows[4] = _winInv6;
            _windows[5] = _winInv100;
            _windows[6] = _winThemes;

            _dragHandles[0] = _dragLifecycle;
            _dragHandles[1] = _dragCounter;
            _dragHandles[2] = _dragList;
            _dragHandles[3] = _dragModals;
            _dragHandles[4] = _dragInv6;
            _dragHandles[5] = _dragInv100;
            _dragHandles[6] = _dragThemes;

            _navButtons[0] = _navLifecycle;
            _navButtons[1] = _navCounter;
            _navButtons[2] = _navList;
            _navButtons[3] = _navModals;
            _navButtons[4] = _navInv6;
            _navButtons[5] = _navInv100;
            _navButtons[6] = _navThemes;
        }

        private void RegisterFixedSlots()
        {
            _fpsSlot = _slotGroup.Add(_fpsLabel, 14);
            _dcSlot = _slotGroup.Add(_dcLabel, 14);
            _stageHeaderSlot = _slotGroup.Add(_stageHeader, 48);
            _benchBadgeSlot = _slotGroup.Add(_benchBadge, 36);
            _lifecycleSlot = _slotGroup.Add(_lifecycleVal, 20);
            _counterSlot = _slotGroup.Add(_counterVal, 16);
            _inv6TitleSlot = _slotGroup.Add(_inv6Title, 32);
            _inv6DescSlot = _slotGroup.Add(_inv6Desc, 84);
            _inv6RaritySlot = _slotGroup.Add(_inv6Rarity, 16);
            _inv100TitleSlot = _slotGroup.Add(_inv100Title, 28);
            _inv100MetaSlot = _slotGroup.Add(_inv100Meta, 28);
            _inv100RaritySlot = _slotGroup.Add(_inv100Rarity, 14);
        }

        private void RegisterIcons()
        {
            var windows = ViewModel.TahoeCatalog.Windows;
            RegisterIcon(_iconLifecycle, HubVectorIconKind.TahoeLifecycle, GetWindowIconColor(windows, TahoeWindowId.Lifecycle));
            RegisterIcon(_iconCounter, HubVectorIconKind.TahoeCounter, GetWindowIconColor(windows, TahoeWindowId.Counter));
            RegisterIcon(_iconList, HubVectorIconKind.TahoeRecycledList, GetWindowIconColor(windows, TahoeWindowId.RecycledList));
            RegisterIcon(_iconModals, HubVectorIconKind.TahoeModals, GetWindowIconColor(windows, TahoeWindowId.Modals));
            RegisterIcon(_iconInv6, HubVectorIconKind.TahoeInv6, GetWindowIconColor(windows, TahoeWindowId.Inventory6));
            RegisterIcon(_iconInv100, HubVectorIconKind.TahoeInv100, GetWindowIconColor(windows, TahoeWindowId.Inventory100));
            RegisterIcon(_iconThemes, HubVectorIconKind.TahoeThemes, GetWindowIconColor(windows, TahoeWindowId.Themes));
            RegisterIcon(_emptyIcon, HubVectorIconKind.TahoeDesktopCommand, ViewModel.TahoeCatalog.Copy.EmptyIconColor);
        }

        private static Color GetWindowIconColor(SUIF.Common.ReadOnlyCatalogCache<TahoeWindowId, TahoeWindowDto> windows, TahoeWindowId id)
        {
            if (windows != null && windows.TryGet(id, out var dto))
            {
                return dto.IconColor;
            }

            return Color.white;
        }

        private void RegisterIcon(VisualElement element, HubVectorIconKind kind, Color color)
        {
            if (element != null)
            {
                AddDisposable(new HubVectorIconEffect(element, kind, color, color));
            }
        }

        private void InitializeDragController()
        {
            if (_windowStage == null)
            {
                return;
            }

            _dragController = new FloatingWindowDragController(
                _windowStage,
                _windows,
                _dragHandles,
                index => ViewModel.OpenOrFocusWindow((TahoeWindowId)index));
            AddDisposable(_dragController);

            var windows = ViewModel.TahoeCatalog.Windows;
            for (int i = 0; i < WindowCount; i++)
            {
                if (windows != null && windows.TryGet((TahoeWindowId)i, out var dto))
                {
                    _dragController.SetInitialOffset(i, dto.InitialOffset);
                }
            }
        }

        private void InitializeVirtualViewports()
        {
            if (_listShell != null && _listViewportEl != null && _listTrack != null && _listThumb != null)
            {
                int visibleRows = ViewModel.ListVisibleRows;
                _listViewport = new VirtualViewportController<RecycledRowSlot>(
                    _listShell,
                    _listViewportEl,
                    _listTrack,
                    _listThumb,
                    visibleRows,
                    visibleRows,
                    CreateRecycledRowSlot,
                    ViewModel.ScrollRecycledList,
                    ViewModel.SetRecycledListScrollNormalized);
                AddDisposable(_listViewport);
            }

            if (_inv100Shell != null && _inv100ViewportEl != null && _inv100Track != null && _inv100Thumb != null)
            {
                int visibleRows = ViewModel.Inv100VisibleRows;
                int slotCount = visibleRows * ViewModel.Inv100Columns;
                _inv100Viewport = new VirtualViewportController<Inv100Slot>(
                    _inv100Shell,
                    _inv100ViewportEl,
                    _inv100Track,
                    _inv100Thumb,
                    visibleRows,
                    slotCount,
                    CreateInv100Slot,
                    ViewModel.ScrollInv100,
                    ViewModel.SetInv100ScrollNormalized);
                AddDisposable(_inv100Viewport);
            }
        }

        private RecycledRowSlot CreateRecycledRowSlot(int index)
        {
            var row = new VisualElement();
            row.AddToClassList("tahoe-list-row");

            var left = new VisualElement();
            left.AddToClassList("tahoe-list-row-left");

            var idxLabel = new Label();
            idxLabel.AddToClassList("tahoe-list-idx");
            idxLabel.AddToClassList("font-mono-fui");

            var titleLabel = new Label();
            titleLabel.AddToClassList("tahoe-list-title");

            var slotBadge = new Label();
            slotBadge.AddToClassList("tahoe-list-slot");
            slotBadge.AddToClassList("font-mono-fui");

            left.Add(idxLabel);
            left.Add(titleLabel);
            row.Add(left);
            row.Add(slotBadge);
            _listViewportEl.Add(row);

            return new RecycledRowSlot(
                _slotGroup.Add(idxLabel, 8),
                _slotGroup.Add(titleLabel, 32),
                _slotGroup.Add(slotBadge, 12));
        }

        private Inv100Slot CreateInv100Slot(int index)
        {
            var btn = new Button();
            btn.AddToClassList("tahoe-inv-slot");
            btn.AddToClassList("tahoe-inv100-slot");

            var codeLabel = new Label();
            codeLabel.AddToClassList("tahoe-inv100-code");
            codeLabel.AddToClassList("font-mono-fui");
            codeLabel.pickingMode = PickingMode.Ignore;

            btn.Add(codeLabel);
            _inv100ViewportEl.Add(btn);

            var slot = new Inv100Slot(btn, _slotGroup.Add(codeLabel, 8));
            Binder.Bind(btn).ToClick(() => ViewModel.SelectInv100(slot.BoundItemIndex));
            return slot;
        }

        private void BuildInventory6Slots()
        {
            if (_inv6Grid == null)
            {
                return;
            }

            int maxSlots = ViewModel.TahoeCatalog.Copy.Inv6SlotCount;
            int count = Mathf.Min(maxSlots, ViewModel.InventoryCount);
            _inv6Buttons = count > 0 ? new Button[count] : System.Array.Empty<Button>();

            for (int i = 0; i < count; i++)
            {
                int slotIndex = i;
                var item = ViewModel.GetInventoryItem(i);
                var btn = new Button();
                btn.name = i switch
                {
                    0 => "tahoe-inv6-slot-0",
                    1 => "tahoe-inv6-slot-1",
                    2 => "tahoe-inv6-slot-2",
                    3 => "tahoe-inv6-slot-3",
                    4 => "tahoe-inv6-slot-4",
                    _ => "tahoe-inv6-slot-5"
                };
                btn.AddToClassList("tahoe-inv-slot");
                btn.AddToClassList("tahoe-inv6-slot");

                var catLabel = new Label();
                catLabel.AddToClassList("tahoe-inv6-cat");
                catLabel.AddToClassList("font-mono-fui");
                catLabel.pickingMode = PickingMode.Ignore;
                catLabel.text = item.Category;

                var nameLabel = new Label();
                nameLabel.AddToClassList("tahoe-inv6-name");
                nameLabel.pickingMode = PickingMode.Ignore;
                nameLabel.text = item.Name;

                btn.Add(catLabel);
                btn.Add(nameLabel);
                Binder.Bind(btn).ToClick(() => ViewModel.SelectInv6(slotIndex));
                _inv6Buttons[i] = btn;
                _inv6Grid.Add(btn);
            }
        }

        private void BindNavigationButtons()
        {
            if (_navLifecycle != null) Binder.Bind(_navLifecycle).ToClick(() => ViewModel.OpenOrFocusWindow(TahoeWindowId.Lifecycle));
            if (_navCounter != null) Binder.Bind(_navCounter).ToClick(() => ViewModel.OpenOrFocusWindow(TahoeWindowId.Counter));
            if (_navList != null) Binder.Bind(_navList).ToClick(() => ViewModel.OpenOrFocusWindow(TahoeWindowId.RecycledList));
            if (_navModals != null) Binder.Bind(_navModals).ToClick(() => ViewModel.OpenOrFocusWindow(TahoeWindowId.Modals));
            if (_navInv6 != null) Binder.Bind(_navInv6).ToClick(() => ViewModel.OpenOrFocusWindow(TahoeWindowId.Inventory6));
            if (_navInv100 != null) Binder.Bind(_navInv100).ToClick(() => ViewModel.OpenOrFocusWindow(TahoeWindowId.Inventory100));
            if (_navThemes != null) Binder.Bind(_navThemes).ToClick(() => ViewModel.OpenOrFocusWindow(TahoeWindowId.Themes));

            if (_closeLifecycle != null) Binder.Bind(_closeLifecycle).ToClick(() => ViewModel.CloseWindow(TahoeWindowId.Lifecycle));
            if (_closeCounter != null) Binder.Bind(_closeCounter).ToClick(() => ViewModel.CloseWindow(TahoeWindowId.Counter));
            if (_closeList != null) Binder.Bind(_closeList).ToClick(() => ViewModel.CloseWindow(TahoeWindowId.RecycledList));
            if (_closeModals != null) Binder.Bind(_closeModals).ToClick(() => ViewModel.CloseWindow(TahoeWindowId.Modals));
            if (_closeInv6 != null) Binder.Bind(_closeInv6).ToClick(() => ViewModel.CloseWindow(TahoeWindowId.Inventory6));
            if (_closeInv100 != null) Binder.Bind(_closeInv100).ToClick(() => ViewModel.CloseWindow(TahoeWindowId.Inventory100));
            if (_closeThemes != null) Binder.Bind(_closeThemes).ToClick(() => ViewModel.CloseWindow(TahoeWindowId.Themes));
        }

        private void BindWindowControls()
        {
            if (_hookInit != null) Binder.Bind(_hookInit).ToClick(() => ViewModel.TriggerLifecycle(LifecycleStageId.Initialize));
            if (_hookOpen != null) Binder.Bind(_hookOpen).ToClick(() => ViewModel.TriggerLifecycle(LifecycleStageId.Open));
            if (_hookShow != null) Binder.Bind(_hookShow).ToClick(() => ViewModel.TriggerLifecycle(LifecycleStageId.Show));
            if (_hookHide != null) Binder.Bind(_hookHide).ToClick(() => ViewModel.TriggerLifecycle(LifecycleStageId.Hide));
            if (_hookClose != null) Binder.Bind(_hookClose).ToClick(() => ViewModel.TriggerLifecycle(LifecycleStageId.Close));

            if (_counterDec != null) Binder.Bind(_counterDec).ToClick(() => ViewModel.StepCounter(-1));
            if (_counterInc != null) Binder.Bind(_counterInc).ToClick(() => ViewModel.StepCounter(1));
            if (_counterReset != null) Binder.Bind(_counterReset).ToClick(ViewModel.ResetCounter);

            if (_modalPresent != null) Binder.Bind(_modalPresent).ToClick(() => ViewModel.ToggleModalSheet(true));
            if (_modalDismiss != null) Binder.Bind(_modalDismiss).ToClick(() => ViewModel.ToggleModalSheet(false));

            if (_themeDark != null) Binder.Bind(_themeDark).ToClick(() => ViewModel.SetTheme(TahoeThemeId.Dark));
            if (_themeWhite != null) Binder.Bind(_themeWhite).ToClick(() => ViewModel.SetTheme(TahoeThemeId.White));
            if (_themeIndigo != null) Binder.Bind(_themeIndigo).ToClick(() => ViewModel.SetTheme(TahoeThemeId.Indigo));
            if (_themeCrimson != null) Binder.Bind(_themeCrimson).ToClick(() => ViewModel.SetTheme(TahoeThemeId.Crimson));
        }

        private void OnAttachToPanel(AttachToPanelEvent evt)
        {
            _keyRoot = evt.destinationPanel?.visualTree;
            if (_keyRoot != null)
            {
                _keyRoot.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
                _keyRoot.RegisterCallback<NavigationCancelEvent>(OnNavigationCancel, TrickleDown.TrickleDown);
            }

            VisualElement.Focus();
        }

        private void OnDetachFromPanel(DetachFromPanelEvent evt)
        {
            if (_keyRoot != null)
            {
                _keyRoot.UnregisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
                _keyRoot.UnregisterCallback<NavigationCancelEvent>(OnNavigationCancel, TrickleDown.TrickleDown);
                _keyRoot = null;
            }
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Escape)
            {
                ViewModel.ReturnToHub();
                evt.StopPropagation();
            }
        }

        private void OnNavigationCancel(NavigationCancelEvent evt)
        {
            ViewModel.ReturnToHub();
            evt.StopPropagation();
        }

        private void ApplyDesktopState(TahoeDesktopStateDto state)
        {
            var formatter = ViewModel.Formatter;
            bool themeChanged = state.Theme != _lastTheme;
            _lastTheme = state.Theme;

            var themes = ViewModel.TahoeCatalog.Themes;
            if (themes != null)
            {
                for (int i = 0; i < themes.Count; i++)
                {
                    VisualElement.RemoveFromClassList(themes[i].CssClass);
                }
            }
            VisualElement.AddToClassList(formatter.GetTahoeThemeCssClass(state.Theme));

            if (themeChanged)
            {
                ScheduleThemeSlotRefresh();
            }

            SetClass(_themeDark, ActiveClass, state.Theme == TahoeThemeId.Dark);
            SetClass(_themeWhite, ActiveClass, state.Theme == TahoeThemeId.White);
            SetClass(_themeIndigo, ActiveClass, state.Theme == TahoeThemeId.Indigo);
            SetClass(_themeCrimson, ActiveClass, state.Theme == TahoeThemeId.Crimson);

            for (int i = 0; i < WindowCount; i++)
            {
                var id = (TahoeWindowId)i;
                bool isOpen = state.IsWindowOpen(id);
                bool wasOpen = (_lastOpenMask & (1 << i)) != 0;
                bool isFocused = state.HasFocusedWindow && state.FocusedWindow == id;

                var win = _windows[i];
                if (win != null)
                {
                    win.style.display = isOpen ? DisplayStyle.Flex : DisplayStyle.None;
                    SetClass(win, FocusClass, isFocused);
                    if (isOpen && (!wasOpen || isFocused))
                    {
                        var parent = win.parent;
                        if (parent != null && parent[parent.childCount - 1] != win)
                        {
                            win.BringToFront();
                        }

                        _dragController?.ClampWindowInsideStage(i);
                    }
                }

                SetClass(_navButtons[i], OpenClass, isOpen);
            }

            _lastOpenMask = state.OpenMask;

            if (_emptyState != null)
            {
                _emptyState.style.display = state.OpenMask == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (_modalSheet != null)
            {
                _modalSheet.style.display = state.IsModalSheetOpen ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (_benchBadge != null)
            {
                bool showBadge = state.IsBenchmarkRunning || state.IsBenchmarkCompleted;
                _benchBadge.style.display = showBadge ? DisplayStyle.Flex : DisplayStyle.None;
            }

            bool inv100SelectionChanged = state.Inventory100SelectedIndex != _lastInv100Selected;
            _lastInv100Selected = state.Inventory100SelectedIndex;
            ApplyDesktopSlots(state, false, inv100SelectionChanged);
        }

        private void ApplyDesktopSlots(TahoeDesktopStateDto state, bool forceList, bool forceInv100)
        {
            var formatter = ViewModel.Formatter;
            if (state.IsBenchmarkRunning || state.IsBenchmarkCompleted)
            {
                _benchBadgeSlot?.SetWritten(state.IsBenchmarkRunning, formatter.TahoeBenchmarkBadge);
            }

            _stageHeaderSlot?.SetWritten(state, formatter.TahoeStageHeader);
            _inv100TitleSlot?.SetWritten(state.Inventory100SelectedIndex, formatter.TahoeInv100Title);
            _inv100MetaSlot?.SetWritten(state.Inventory100SelectedIndex, formatter.TahoeInv100Meta);
            _inv100RaritySlot?.SetWritten(state.Inventory100SelectedIndex, formatter.TahoeInv100Rarity);

            _listViewport?.Render(
                state.ListScrollStep,
                ViewModel.ListTotalRows,
                (this, state.ListScrollStep),
                static (slot, slotIndex, ctx) => ctx.Item1.BindRecycledRow(slot, ctx.ListScrollStep + slotIndex),
                forceList);

            int inv100TotalRows = Mathf.CeilToInt((float)ViewModel.Inv100TotalItems / ViewModel.Inv100Columns);
            _inv100Viewport?.Render(
                state.Inv100ScrollStep,
                inv100TotalRows,
                (this, state.Inv100ScrollStep, state.Inventory100SelectedIndex),
                static (slot, slotIndex, ctx) => ctx.Item1.BindInv100Slot(
                    slot,
                    ctx.Inv100ScrollStep * ctx.Item1.ViewModel.Inv100Columns + slotIndex,
                    ctx.Inventory100SelectedIndex),
                forceInv100);
        }

        private void BindRecycledRow(RecycledRowSlot slot, int dataIndex)
        {
            var formatter = ViewModel.Formatter;
            slot.IndexSlot?.SetWritten(dataIndex, formatter.TahoeListRowIndex);
            slot.TitleSlot?.SetWritten(dataIndex, formatter.TahoeListRowTitle);
            slot.BadgeSlot?.SetWritten(dataIndex, formatter.TahoeListRowSlot);
        }

        private void BindInv100Slot(Inv100Slot slot, int itemIndex, int selectedIndex)
        {
            bool valid = itemIndex >= 0 && itemIndex < ViewModel.Inv100TotalItems;
            slot.Button.style.display = valid ? StyleKeyword.Null : DisplayStyle.None;
            if (!valid)
            {
                return;
            }

            slot.BoundItemIndex = itemIndex;
            slot.CodeSlot?.SetWritten(itemIndex, ViewModel.Formatter.TahoeInv100SlotCode);
            SetClass(slot.Button, SelectedClass, itemIndex == selectedIndex);
        }

        private void ApplyLifecycle(LifecycleViewDto dto)
        {
            _lifecycleSlot?.SetWritten(dto.CurrentStage, ViewModel.Formatter.TahoeLifecycleStage);
            SetClass(_hookInit, ActiveClass, dto.CurrentStage == LifecycleStageId.Initialize);
            SetClass(_hookOpen, ActiveClass, dto.CurrentStage == LifecycleStageId.Open);
            SetClass(_hookShow, ActiveClass, dto.CurrentStage == LifecycleStageId.Show);
            SetClass(_hookHide, ActiveClass, dto.CurrentStage == LifecycleStageId.Hide);
            SetClass(_hookClose, ActiveClass, dto.CurrentStage == LifecycleStageId.Close);
        }

        private void ApplyCounter(CounterViewDto dto)
        {
            _counterSlot?.SetWritten(dto.CurrentValue, ViewModel.Formatter.TahoeCounterValue);
        }

        private void ApplyInv6(InventoryViewDto dto)
        {
            int count = ViewModel.InventoryCount;
            if (count == 0)
            {
                return;
            }

            int idx = Mathf.Clamp(dto.SelectedIndex, 0, count - 1);
            for (int i = 0; i < _inv6Buttons.Length; i++)
            {
                SetClass(_inv6Buttons[i], SelectedClass, i == idx);
            }

            var item = ViewModel.GetInventoryItem(idx);
            _inv6TitleSlot?.SetText(item.Name);
            _inv6DescSlot?.SetText(item.Description);
            _inv6RaritySlot?.SetText(item.RarityBadge);
        }

        private void ApplyTelemetry(FrameTelemetryDto dto)
        {
            var formatter = ViewModel.Formatter;
            _fpsSlot?.SetWritten(dto, formatter.TahoeFpsReadout);
            _dcSlot?.SetWritten(dto, formatter.TahoeDcReadout);
        }

        private void ScheduleThemeSlotRefresh()
        {
            if (_refreshThemeAction == null)
            {
                return;
            }

            if (_themeRefreshSchedule == null)
            {
                _themeRefreshSchedule = VisualElement.schedule.Execute(_refreshThemeAction);
            }

            _themeRefreshSchedule.ExecuteLater(16);
        }

        private void RefreshThemeTintedSlots()
        {
            _slotGroup?.RefreshRenderedTints();
        }

        private static void SetClass(VisualElement element, string className, bool active)
        {
            if (element == null)
            {
                return;
            }

            if (active) element.AddToClassList(className);
            else element.RemoveFromClassList(className);
        }

        private sealed class RecycledRowSlot
        {
            public readonly FixedTextSlot IndexSlot;
            public readonly FixedTextSlot TitleSlot;
            public readonly FixedTextSlot BadgeSlot;

            public RecycledRowSlot(FixedTextSlot indexSlot, FixedTextSlot titleSlot, FixedTextSlot badgeSlot)
            {
                IndexSlot = indexSlot;
                TitleSlot = titleSlot;
                BadgeSlot = badgeSlot;
            }
        }

        private sealed class Inv100Slot
        {
            public readonly Button Button;
            public readonly FixedTextSlot CodeSlot;
            public int BoundItemIndex;

            public Inv100Slot(Button button, FixedTextSlot codeSlot)
            {
                Button = button;
                CodeSlot = codeSlot;
            }
        }
    }
}
