using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using global::R3;
using SUIF.API;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Data;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace SUIF.Showcase.Services
{
    public interface ICraneManipulatorService : IShowcaseModuleService, IDisposable
    {
        RetroCraneCatalogDto Catalog { get; }
        ReadOnlyReactiveProperty<CraneStateDto> State { get; }
        void SetDirectionHeld(CraneMoveAxis axis, bool held);
        void SetStatusMessage(string badge, string instruction);
        void Reset();
        void ClearInputs();
    }

    public sealed class CraneManipulatorService : ICraneManipulatorService, ITickable
    {
        private const float MoveSpeedPerSecond = 0.72f;

        private readonly ScopedCatalogHandle<ShowcaseRetroCraneCatalog, RetroCraneCatalogDto> _catalogHandle;
        private readonly ReactiveProperty<CraneStateDto> _state;

        private RetroCraneCatalogDto _catalog;
        private bool _uiUpHeld;
        private bool _uiDownHeld;
        private bool _uiLeftHeld;
        private bool _uiRightHeld;
        private bool _keyUpHeld;
        private bool _keyDownHeld;
        private bool _keyLeftHeld;
        private bool _keyRightHeld;
        private float _normalizedX;
        private float _normalizedY;
        private int _resetCount;
        private CraneMoveAxis _lastPromptAxis;
        private string _activeBadge = string.Empty;
        private string _activeInstruction = string.Empty;

        public bool IsLoaded => _catalogHandle.IsLoaded;
        public RetroCraneCatalogDto Catalog => _catalog;
        public ReadOnlyReactiveProperty<CraneStateDto> State => _state;

        public CraneManipulatorService(IDataProvider dataProvider)
        {
            _catalogHandle = new ScopedCatalogHandle<ShowcaseRetroCraneCatalog, RetroCraneCatalogDto>(
                dataProvider,
                ShowcaseDataKeys.RetroCraneCatalog,
                DataRetentionMode.ReleaseSourceAfterExtract);

            _state = new ReactiveProperty<CraneStateDto>(default);
        }

        public UniTask AcquireAsync(CancellationToken ct = default)
        {
            return _catalogHandle.AcquireAsync(OnCatalogLoaded, ct);
        }

        public void Release()
        {
            ClearInputs();
            _catalogHandle.Release(OnCatalogUnloaded);
        }

        public void SetDirectionHeld(CraneMoveAxis axis, bool held)
        {
            switch (axis)
            {
                case CraneMoveAxis.Up:
                    _uiUpHeld = held;
                    break;
                case CraneMoveAxis.Down:
                    _uiDownHeld = held;
                    break;
                case CraneMoveAxis.Left:
                    _uiLeftHeld = held;
                    break;
                case CraneMoveAxis.Right:
                    _uiRightHeld = held;
                    break;
            }

            if (held)
            {
                _lastPromptAxis = axis;
                ResolvePrompt(axis);
            }

            PublishState(ResolveDominantAxis());
        }

        public void Reset()
        {
            _uiUpHeld = false;
            _uiDownHeld = false;
            _uiLeftHeld = false;
            _uiRightHeld = false;
            _normalizedX = 0f;
            _normalizedY = 0f;
            _resetCount++;
            _lastPromptAxis = CraneMoveAxis.None;
            _activeBadge = _catalog.RecalibratedBadge ?? string.Empty;
            _activeInstruction = _catalog.DefaultInstruction ?? string.Empty;
            PublishState(CraneMoveAxis.None);
        }

        public void SetStatusMessage(string badge, string instruction)
        {
            _activeBadge = badge ?? string.Empty;
            _activeInstruction = instruction ?? string.Empty;
            PublishState(ResolveDominantAxis());
        }

        public void ClearInputs()
        {
            _uiUpHeld = false;
            _uiDownHeld = false;
            _uiLeftHeld = false;
            _uiRightHeld = false;
            _keyUpHeld = false;
            _keyDownHeld = false;
            _keyLeftHeld = false;
            _keyRightHeld = false;
            PublishState(CraneMoveAxis.None);
        }

        public void Tick()
        {
            if (!_catalogHandle.IsLoaded)
            {
                return;
            }

            var keyboardStateChanged = PollKeyboard();

            var up = _uiUpHeld || _keyUpHeld;
            var down = _uiDownHeld || _keyDownHeld;
            var left = _uiLeftHeld || _keyLeftHeld;
            var right = _uiRightHeld || _keyRightHeld;

            var dx = (right ? 1f : 0f) - (left ? 1f : 0f);
            var dy = (up ? 1f : 0f) - (down ? 1f : 0f);

            if (Mathf.Approximately(dx, 0f) && Mathf.Approximately(dy, 0f))
            {
                if (keyboardStateChanged)
                {
                    PublishState(ResolveDominantAxis());
                }
                return;
            }

            var dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            var nextX = Mathf.Clamp(_normalizedX + dx * MoveSpeedPerSecond * dt, -1f, 1f);
            var nextY = Mathf.Clamp(_normalizedY + dy * MoveSpeedPerSecond * dt, -1f, 1f);

            var moved = !Mathf.Approximately(nextX, _normalizedX) || !Mathf.Approximately(nextY, _normalizedY);
            _normalizedX = nextX;
            _normalizedY = nextY;

            if (moved || keyboardStateChanged)
            {
                PublishState(ResolveDominantAxis());
            }
        }

        public void Dispose()
        {
            Release();
            _state.Dispose();
        }

        private bool PollKeyboard()
        {
            var kb = Keyboard.current;
            if (kb == null)
            {
                return false;
            }

            if (kb.rKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
            {
                Reset();
                return false;
            }

            var nextUp = kb.wKey.isPressed || kb.upArrowKey.isPressed;
            var nextDown = kb.sKey.isPressed || kb.downArrowKey.isPressed;
            var nextLeft = kb.aKey.isPressed || kb.leftArrowKey.isPressed;
            var nextRight = kb.dKey.isPressed || kb.rightArrowKey.isPressed;

            var changed = nextUp != _keyUpHeld
                || nextDown != _keyDownHeld
                || nextLeft != _keyLeftHeld
                || nextRight != _keyRightHeld;

            if (!changed)
            {
                return false;
            }

            if (nextUp && !_keyUpHeld) ActivatePrompt(CraneMoveAxis.Up);
            else if (nextDown && !_keyDownHeld) ActivatePrompt(CraneMoveAxis.Down);
            else if (nextLeft && !_keyLeftHeld) ActivatePrompt(CraneMoveAxis.Left);
            else if (nextRight && !_keyRightHeld) ActivatePrompt(CraneMoveAxis.Right);

            _keyUpHeld = nextUp;
            _keyDownHeld = nextDown;
            _keyLeftHeld = nextLeft;
            _keyRightHeld = nextRight;
            return true;
        }

        private void ActivatePrompt(CraneMoveAxis axis)
        {
            _lastPromptAxis = axis;
            ResolvePrompt(axis);
        }

        private void OnCatalogLoaded(RetroCraneCatalogDto catalog)
        {
            _catalog = catalog;
            _normalizedX = 0f;
            _normalizedY = 0f;
            _lastPromptAxis = CraneMoveAxis.None;
            _activeBadge = catalog.ReadyBadge ?? string.Empty;
            _activeInstruction = catalog.DefaultInstruction ?? string.Empty;
            PublishState(CraneMoveAxis.None);
        }

        private void OnCatalogUnloaded()
        {
            _catalog = default;
            _activeBadge = string.Empty;
            _activeInstruction = string.Empty;
        }

        private CraneMoveAxis ResolveDominantAxis()
        {
            var up = _uiUpHeld || _keyUpHeld;
            var down = _uiDownHeld || _keyDownHeld;
            var left = _uiLeftHeld || _keyLeftHeld;
            var right = _uiRightHeld || _keyRightHeld;

            if (up && !down) return CraneMoveAxis.Up;
            if (down && !up) return CraneMoveAxis.Down;
            if (left && !right) return CraneMoveAxis.Left;
            if (right && !left) return CraneMoveAxis.Right;
            return CraneMoveAxis.None;
        }

        private void ResolvePrompt(CraneMoveAxis axis)
        {
            if (_catalog.AxisPrompts != null && _catalog.AxisPrompts.TryGet(axis, out var prompt))
            {
                _activeBadge = prompt.AxisBadge;
                _activeInstruction = prompt.Instruction;
            }
        }

        private void PublishState(CraneMoveAxis activeAxis)
        {
            var isMoving = _uiUpHeld || _uiDownHeld || _uiLeftHeld || _uiRightHeld
                || _keyUpHeld || _keyDownHeld || _keyLeftHeld || _keyRightHeld;
            var coordX = Mathf.RoundToInt(_normalizedX * 99f);
            var coordY = Mathf.RoundToInt(_normalizedY * 99f);

            _state.Value = new CraneStateDto(
                _normalizedX,
                _normalizedY,
                coordX,
                coordY,
                activeAxis,
                isMoving,
                _resetCount,
                _activeBadge,
                _activeInstruction);
        }
    }
}
