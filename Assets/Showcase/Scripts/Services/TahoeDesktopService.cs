using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using global::R3;
using SUIF.Showcase.Common;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Formatting;
using UnityEngine;

namespace SUIF.Showcase.Services
{
    public interface ITahoeDesktopService : IDisposable
    {
        ReadOnlyReactiveProperty<TahoeDesktopStateDto> State { get; }
        int ListVisibleRows { get; }
        int ListTotalRows { get; }
        int Inv100VisibleRows { get; }
        int Inv100Columns { get; }
        int Inv100TotalItems { get; }
        void OpenOrFocusWindow(TahoeWindowId windowId);
        void CloseWindow(TahoeWindowId windowId);
        void OpenAllWindows();
        void CloseAllWindows();
        void ToggleModalSheet(bool show);
        void SelectInventory100(int index);
        void ScrollRecycledList(int rowDelta);
        void SetRecycledListScrollNormalized(float normalized);
        void ScrollInv100(int rowDelta);
        void SetInv100ScrollNormalized(float normalized);
        void SetTheme(TahoeThemeId themeId);
        UniTask RunBenchmarkAsync(CancellationToken ct = default);
    }

    public sealed class TahoeDesktopService : ITahoeDesktopService
    {
        private const int AllWindowsMask = (1 << 7) - 1;
        private const int DefaultListVisibleRows = 7;
        private const int DefaultListTotalRows = 60;
        private const int DefaultInv100VisibleRows = 4;
        private const int DefaultInv100Columns = 5;
        private const int DefaultInv100TotalItems = 100;

        private readonly ICounterService _counterService;
        private readonly IShowcaseTextFormatter _formatter;
        private readonly ReactiveProperty<TahoeDesktopStateDto> _state;

        private CancellationTokenSource _benchmarkCts;
        private bool _disposed;

        public ReadOnlyReactiveProperty<TahoeDesktopStateDto> State => _state;
        public int ListVisibleRows => DefaultListVisibleRows;
        public int ListTotalRows => _formatter != null && _formatter.TahoeCatalog.Copy.RecycledRowCount > 0
            ? _formatter.TahoeCatalog.Copy.RecycledRowCount
            : DefaultListTotalRows;
        public int Inv100VisibleRows => DefaultInv100VisibleRows;
        public int Inv100Columns => DefaultInv100Columns;
        public int Inv100TotalItems => _formatter != null && _formatter.TahoeCatalog.Copy.Inv100SlotCount > 0
            ? _formatter.TahoeCatalog.Copy.Inv100SlotCount
            : DefaultInv100TotalItems;
        private int Inv100TotalRows => Mathf.CeilToInt((float)Inv100TotalItems / Inv100Columns);

        public TahoeDesktopService(ICounterService counterService, IShowcaseTextFormatter formatter = null)
        {
            _counterService = counterService ?? throw new ArgumentNullException(nameof(counterService));
            _formatter = formatter;

            int initialMask = 1 << (int)TahoeWindowId.RecycledList;
            _state = new ReactiveProperty<TahoeDesktopStateDto>(
                new TahoeDesktopStateDto(
                    TahoeThemeId.Dark,
                    true,
                    TahoeWindowId.RecycledList,
                    initialMask,
                    false,
                    false,
                    false,
                    0,
                    0,
                    0));
        }

        public void OpenOrFocusWindow(TahoeWindowId windowId)
        {
            UpdateState(hasFocusedWindow: true, focusedWindow: windowId, openMask: _state.Value.OpenMask | (1 << (int)windowId));
        }

        public void CloseWindow(TahoeWindowId windowId)
        {
            var current = _state.Value;
            int nextMask = current.OpenMask & ~(1 << (int)windowId);
            bool hasFocused = current.HasFocusedWindow;
            TahoeWindowId nextFocus = current.FocusedWindow;

            if (current.HasFocusedWindow && current.FocusedWindow == windowId)
            {
                hasFocused = TryFindFallbackWindow(nextMask, out nextFocus);
            }

            UpdateState(hasFocusedWindow: hasFocused, focusedWindow: nextFocus, openMask: nextMask);
        }

        public void OpenAllWindows()
        {
            UpdateState(hasFocusedWindow: true, focusedWindow: TahoeWindowId.Themes, openMask: AllWindowsMask);
        }

        public void CloseAllWindows()
        {
            UpdateState(hasFocusedWindow: false, focusedWindow: TahoeWindowId.Lifecycle, openMask: 0, isModalSheetOpen: false);
        }

        public void ToggleModalSheet(bool show)
        {
            UpdateState(isModalSheetOpen: show);
        }

        public void SelectInventory100(int index)
        {
            if (index < 0 || index >= Inv100TotalItems)
            {
                return;
            }

            UpdateState(inventory100SelectedIndex: index);
        }

        public void ScrollRecycledList(int rowDelta)
        {
            int next = VirtualScrollMath.StepRow(_state.Value.ListScrollStep, rowDelta, ListTotalRows, ListVisibleRows);
            if (next != _state.Value.ListScrollStep)
            {
                UpdateState(listScrollStep: next);
            }
        }

        public void SetRecycledListScrollNormalized(float normalized)
        {
            int next = VirtualScrollMath.FromNormalized(normalized, ListTotalRows, ListVisibleRows);
            if (next != _state.Value.ListScrollStep)
            {
                UpdateState(listScrollStep: next);
            }
        }

        public void ScrollInv100(int rowDelta)
        {
            int next = VirtualScrollMath.StepRow(_state.Value.Inv100ScrollStep, rowDelta, Inv100TotalRows, Inv100VisibleRows);
            if (next != _state.Value.Inv100ScrollStep)
            {
                UpdateState(inv100ScrollStep: next);
            }
        }

        public void SetInv100ScrollNormalized(float normalized)
        {
            int next = VirtualScrollMath.FromNormalized(normalized, Inv100TotalRows, Inv100VisibleRows);
            if (next != _state.Value.Inv100ScrollStep)
            {
                UpdateState(inv100ScrollStep: next);
            }
        }

        public void SetTheme(TahoeThemeId themeId)
        {
            UpdateState(theme: themeId);
        }

        public async UniTask RunBenchmarkAsync(CancellationToken ct = default)
        {
            if (_disposed || _state.Value.IsBenchmarkRunning)
            {
                return;
            }

            _benchmarkCts?.Cancel();
            _benchmarkCts?.Dispose();
            _benchmarkCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            var linkedCt = _benchmarkCts.Token;

            UpdateState(
                hasFocusedWindow: true,
                focusedWindow: TahoeWindowId.Themes,
                openMask: AllWindowsMask,
                isBenchmarkRunning: true,
                isBenchmarkCompleted: false,
                listScrollStep: 0,
                inv100ScrollStep: 0);

            try
            {
                for (int step = 1; step <= 6; step++)
                {
                    await UniTask.Delay(TimeSpan.FromMilliseconds(140), cancellationToken: linkedCt);
                    _counterService.UpdateCounter(12);

                    int listRow = VirtualScrollMath.ClampFirstRow(step * 4, ListTotalRows, ListVisibleRows);
                    int invRow = VirtualScrollMath.ClampFirstRow(step * 2, Inv100TotalRows, Inv100VisibleRows);

                    UpdateState(
                        isBenchmarkRunning: true,
                        isBenchmarkCompleted: false,
                        inventory100SelectedIndex: (step * 7) % Inv100TotalItems,
                        listScrollStep: listRow,
                        inv100ScrollStep: invRow);
                }

                UpdateState(isBenchmarkRunning: false, isBenchmarkCompleted: true);
            }
            catch (OperationCanceledException)
            {
                UpdateState(isBenchmarkRunning: false);
            }
        }

        private void UpdateState(
            TahoeThemeId? theme = null,
            bool? hasFocusedWindow = null,
            TahoeWindowId? focusedWindow = null,
            int? openMask = null,
            bool? isModalSheetOpen = null,
            bool? isBenchmarkRunning = null,
            bool? isBenchmarkCompleted = null,
            int? inventory100SelectedIndex = null,
            int? listScrollStep = null,
            int? inv100ScrollStep = null)
        {
            var current = _state.Value;
            _state.Value = new TahoeDesktopStateDto(
                theme ?? current.Theme,
                hasFocusedWindow ?? current.HasFocusedWindow,
                focusedWindow ?? current.FocusedWindow,
                openMask ?? current.OpenMask,
                isModalSheetOpen ?? current.IsModalSheetOpen,
                isBenchmarkRunning ?? current.IsBenchmarkRunning,
                isBenchmarkCompleted ?? current.IsBenchmarkCompleted,
                inventory100SelectedIndex ?? current.Inventory100SelectedIndex,
                listScrollStep ?? current.ListScrollStep,
                inv100ScrollStep ?? current.Inv100ScrollStep);
        }

        private static bool TryFindFallbackWindow(int mask, out TahoeWindowId windowId)
        {
            for (int i = 6; i >= 0; i--)
            {
                if ((mask & (1 << i)) != 0)
                {
                    windowId = (TahoeWindowId)i;
                    return true;
                }
            }

            windowId = TahoeWindowId.Lifecycle;
            return false;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _benchmarkCts?.Cancel();
            _benchmarkCts?.Dispose();
            _state.Dispose();
        }
    }
}
