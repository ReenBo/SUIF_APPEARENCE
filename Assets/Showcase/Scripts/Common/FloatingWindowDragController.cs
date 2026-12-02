using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Common
{
    public sealed class FloatingWindowDragController : IDisposable
    {
        private readonly VisualElement _stage;
        private readonly VisualElement[] _windows;
        private readonly VisualElement[] _dragHandles;
        private readonly Vector2[] _offsets;
        private readonly Action<int> _onFocusWindow;

        private int _draggingIndex = -1;
        private int _dragPointerId = -1;
        private Vector2 _dragStartPointer;
        private Vector2 _dragStartOffset;
        private bool _disposed;

        public FloatingWindowDragController(
            VisualElement stage,
            VisualElement[] windows,
            VisualElement[] dragHandles,
            Action<int> onFocusWindow)
        {
            _stage = stage ?? throw new ArgumentNullException(nameof(stage));
            _windows = windows ?? throw new ArgumentNullException(nameof(windows));
            _dragHandles = dragHandles ?? throw new ArgumentNullException(nameof(dragHandles));
            _onFocusWindow = onFocusWindow ?? throw new ArgumentNullException(nameof(onFocusWindow));
            _offsets = new Vector2[_windows.Length];

            for (int i = 0; i < _windows.Length; i++)
            {
                if (_windows[i] != null)
                {
                    _windows[i].userData = i;
                    _windows[i].RegisterCallback<PointerDownEvent>(OnWindowPointerDown);
                }

                if (i < _dragHandles.Length && _dragHandles[i] != null)
                {
                    _dragHandles[i].userData = i;
                    _dragHandles[i].RegisterCallback<PointerDownEvent>(OnDragPointerDown);
                    _dragHandles[i].RegisterCallback<PointerMoveEvent>(OnDragPointerMove);
                    _dragHandles[i].RegisterCallback<PointerUpEvent>(OnDragPointerUp);
                    _dragHandles[i].RegisterCallback<PointerCaptureOutEvent>(OnDragCaptureOut);
                }
            }

            _stage.RegisterCallback<GeometryChangedEvent>(OnStageGeometryChanged);
        }

        public void SetInitialOffset(int index, Vector2 offset)
        {
            if (index < 0 || index >= _windows.Length)
            {
                return;
            }

            _offsets[index] = offset;
            var win = _windows[index];
            if (win != null)
            {
                win.style.translate = new Translate(offset.x, offset.y);
            }
        }

        public void ClampWindowInsideStage(int index)
        {
            if (_disposed || index < 0 || index >= _windows.Length)
            {
                return;
            }

            var win = _windows[index];
            if (win == null || win.resolvedStyle.display == DisplayStyle.None)
            {
                return;
            }

            var stageRect = _stage.contentRect;
            if (stageRect.width <= 1f || stageRect.height <= 1f)
            {
                return;
            }

            Vector2 clamped = ClampOffset(_offsets[index], win, stageRect);
            if ((clamped - _offsets[index]).sqrMagnitude > 0.01f)
            {
                _offsets[index] = clamped;
                win.style.translate = new Translate(clamped.x, clamped.y);
            }
        }

        private void OnStageGeometryChanged(GeometryChangedEvent evt)
        {
            for (int i = 0; i < _windows.Length; i++)
            {
                ClampWindowInsideStage(i);
            }
        }

        private void OnWindowPointerDown(PointerDownEvent evt)
        {
            if (!_disposed && evt.currentTarget is VisualElement win && win.userData is int index)
            {
                _onFocusWindow(index);
            }
        }

        private void OnDragPointerDown(PointerDownEvent evt)
        {
            if (_disposed || evt.button != 0 || evt.currentTarget is not VisualElement handle || handle.userData is not int index)
            {
                return;
            }

            if (evt.target is Button || (evt.target as VisualElement)?.GetFirstAncestorOfType<Button>() != null)
            {
                return;
            }

            _onFocusWindow(index);
            _draggingIndex = index;
            _dragPointerId = evt.pointerId;
            _dragStartPointer = evt.position;
            _dragStartOffset = _offsets[index];
            handle.CapturePointer(evt.pointerId);
            evt.StopPropagation();
        }

        private void OnDragPointerMove(PointerMoveEvent evt)
        {
            if (_disposed || _draggingIndex < 0 || evt.pointerId != _dragPointerId)
            {
                return;
            }

            var win = _windows[_draggingIndex];
            if (win == null)
            {
                return;
            }

            Vector2 delta = (Vector2)evt.position - _dragStartPointer;
            Vector2 next = ClampOffset(_dragStartOffset + delta, win, _stage.contentRect);
            _offsets[_draggingIndex] = next;
            win.style.translate = new Translate(next.x, next.y);
        }

        private void OnDragPointerUp(PointerUpEvent evt)
        {
            if (_draggingIndex >= 0 && evt.pointerId == _dragPointerId && evt.currentTarget is VisualElement handle)
            {
                if (handle.HasPointerCapture(evt.pointerId))
                {
                    handle.ReleasePointer(evt.pointerId);
                }

                _draggingIndex = -1;
                _dragPointerId = -1;
            }
        }

        private void OnDragCaptureOut(PointerCaptureOutEvent evt)
        {
            _draggingIndex = -1;
            _dragPointerId = -1;
        }

        private static Vector2 ClampOffset(Vector2 desired, VisualElement win, Rect stageRect)
        {
            float winW = win.layout.width > 10f ? win.layout.width : 380f;
            float winH = win.layout.height > 10f ? win.layout.height : 280f;
            float maxX = Mathf.Max(0f, stageRect.width - winW);
            float maxY = Mathf.Max(0f, stageRect.height - winH);
            return new Vector2(
                Mathf.Clamp(desired.x, 0f, maxX),
                Mathf.Clamp(desired.y, 0f, maxY));
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _stage.UnregisterCallback<GeometryChangedEvent>(OnStageGeometryChanged);

            for (int i = 0; i < _windows.Length; i++)
            {
                if (_windows[i] != null)
                {
                    _windows[i].UnregisterCallback<PointerDownEvent>(OnWindowPointerDown);
                }

                if (i < _dragHandles.Length && _dragHandles[i] != null)
                {
                    _dragHandles[i].UnregisterCallback<PointerDownEvent>(OnDragPointerDown);
                    _dragHandles[i].UnregisterCallback<PointerMoveEvent>(OnDragPointerMove);
                    _dragHandles[i].UnregisterCallback<PointerUpEvent>(OnDragPointerUp);
                    _dragHandles[i].UnregisterCallback<PointerCaptureOutEvent>(OnDragCaptureOut);
                }
            }
        }
    }
}
