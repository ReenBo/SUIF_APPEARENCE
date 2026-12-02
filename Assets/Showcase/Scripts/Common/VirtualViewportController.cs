using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Common
{
    public sealed class VirtualViewportController<TSlot> : IDisposable
    {
        private const string DraggingClass = "is-dragging";
        private const float MinThumbHeight = 28f;

        private readonly VisualElement _wheelTarget;
        private readonly VisualElement _track;
        private readonly VisualElement _thumb;
        private readonly TSlot[] _slots;
        private readonly Action<int> _onScrollRows;
        private readonly Action<float> _onScrollNormalized;
        private readonly int _visibleRows;

        private int _lastFirstRow = -1;
        private int _lastTotalRows = -1;
        private float _lastTrackHeight = -1f;
        private float _currentThumbHeight = MinThumbHeight;
        private int _dragPointerId = -1;
        private bool _disposed;

        public int SlotCount => _slots.Length;

        public VirtualViewportController(
            VisualElement wheelTarget,
            VisualElement slotContainer,
            VisualElement track,
            VisualElement thumb,
            int visibleRows,
            int slotCount,
            Func<int, TSlot> slotFactory,
            Action<int> onScrollRows,
            Action<float> onScrollNormalized)
        {
            _wheelTarget = wheelTarget ?? throw new ArgumentNullException(nameof(wheelTarget));
            if (slotContainer == null) throw new ArgumentNullException(nameof(slotContainer));
            _track = track ?? throw new ArgumentNullException(nameof(track));
            _thumb = thumb ?? throw new ArgumentNullException(nameof(thumb));
            if (slotFactory == null) throw new ArgumentNullException(nameof(slotFactory));
            _onScrollRows = onScrollRows ?? throw new ArgumentNullException(nameof(onScrollRows));
            _onScrollNormalized = onScrollNormalized ?? throw new ArgumentNullException(nameof(onScrollNormalized));

            _visibleRows = Mathf.Max(1, visibleRows);
            int capacity = Mathf.Max(1, slotCount);
            _slots = new TSlot[capacity];
            for (int i = 0; i < capacity; i++)
            {
                _slots[i] = slotFactory(i);
            }

            _wheelTarget.RegisterCallback<WheelEvent>(OnWheel);
            _track.RegisterCallback<PointerDownEvent>(OnTrackPointerDown);
            _track.RegisterCallback<PointerMoveEvent>(OnTrackPointerMove);
            _track.RegisterCallback<PointerUpEvent>(OnTrackPointerUp);
            _track.RegisterCallback<PointerCaptureOutEvent>(OnTrackPointerCaptureOut);
            _track.RegisterCallback<GeometryChangedEvent>(OnTrackGeometryChanged);
        }

        public TSlot GetSlot(int index)
        {
            return _slots[index];
        }

        public void Render<TState>(
            int firstRow,
            int totalRows,
            TState state,
            Action<TSlot, int, TState> bindSlot,
            bool forceRebind = false)
        {
            if (_disposed)
            {
                return;
            }

            int clampedFirst = VirtualScrollMath.ClampFirstRow(firstRow, totalRows, _visibleRows);
            bool rowsChanged = clampedFirst != _lastFirstRow || totalRows != _lastTotalRows;
            if (rowsChanged || forceRebind)
            {
                for (int i = 0; i < _slots.Length; i++)
                {
                    bindSlot(_slots[i], i, state);
                }
            }

            _lastFirstRow = clampedFirst;
            _lastTotalRows = totalRows;
            SyncThumb(clampedFirst, totalRows);
        }

        private void SyncThumb(int firstRow, int totalRows)
        {
            float trackHeight = _track.contentRect.height;
            if (trackHeight <= 1f)
            {
                return;
            }

            _lastTrackHeight = trackHeight;
            VirtualScrollMath.ComputeThumbMetrics(
                firstRow,
                totalRows,
                _visibleRows,
                trackHeight,
                MinThumbHeight,
                out float thumbHeight,
                out float thumbOffsetY);

            _currentThumbHeight = thumbHeight;
            _thumb.style.height = thumbHeight;
            _thumb.style.translate = new Translate(0f, thumbOffsetY);
        }

        private void OnWheel(WheelEvent evt)
        {
            if (_disposed || Mathf.Abs(evt.delta.y) <= 0.001f)
            {
                return;
            }

            int direction = evt.delta.y > 0f ? 1 : -1;
            _onScrollRows(direction);
            evt.StopPropagation();
        }

        private void OnTrackPointerDown(PointerDownEvent evt)
        {
            if (_disposed || evt.button != 0)
            {
                return;
            }

            _dragPointerId = evt.pointerId;
            _track.CapturePointer(evt.pointerId);
            _thumb.AddToClassList(DraggingClass);
            EmitNormalizedScroll(evt.localPosition.y);
            evt.StopPropagation();
        }

        private void OnTrackPointerMove(PointerMoveEvent evt)
        {
            if (_disposed || _dragPointerId != evt.pointerId)
            {
                return;
            }

            EmitNormalizedScroll(evt.localPosition.y);
            evt.StopPropagation();
        }

        private void OnTrackPointerUp(PointerUpEvent evt)
        {
            if (_dragPointerId != evt.pointerId)
            {
                return;
            }

            if (_track.HasPointerCapture(evt.pointerId))
            {
                _track.ReleasePointer(evt.pointerId);
            }

            EndDrag();
            evt.StopPropagation();
        }

        private void OnTrackPointerCaptureOut(PointerCaptureOutEvent evt)
        {
            EndDrag();
        }

        private void OnTrackGeometryChanged(GeometryChangedEvent evt)
        {
            if (_disposed || _lastFirstRow < 0)
            {
                return;
            }

            float nextHeight = evt.newRect.height;
            if (Mathf.Abs(nextHeight - _lastTrackHeight) > 0.5f)
            {
                SyncThumb(_lastFirstRow, _lastTotalRows);
            }
        }

        private void EmitNormalizedScroll(float localY)
        {
            float trackHeight = _track.contentRect.height;
            if (trackHeight <= 1f)
            {
                return;
            }

            float normalized = VirtualScrollMath.ComputeNormalizedFromPointer(localY, trackHeight, _currentThumbHeight);
            _onScrollNormalized(normalized);
        }

        private void EndDrag()
        {
            _dragPointerId = -1;
            _thumb.RemoveFromClassList(DraggingClass);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _wheelTarget.UnregisterCallback<WheelEvent>(OnWheel);
            _track.UnregisterCallback<PointerDownEvent>(OnTrackPointerDown);
            _track.UnregisterCallback<PointerMoveEvent>(OnTrackPointerMove);
            _track.UnregisterCallback<PointerUpEvent>(OnTrackPointerUp);
            _track.UnregisterCallback<PointerCaptureOutEvent>(OnTrackPointerCaptureOut);
            _track.UnregisterCallback<GeometryChangedEvent>(OnTrackGeometryChanged);
        }
    }
}
