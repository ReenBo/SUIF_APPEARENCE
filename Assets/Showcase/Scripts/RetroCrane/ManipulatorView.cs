using Cysharp.Text;
using SUIF.Attributes;
using SUIF.Base;
using SUIF.Binding;
using SUIF.R3.Extensions;
using SUIF.Showcase.Benchmark;
using SUIF.Showcase.Contracts;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.Showcase.RetroCrane
{
    [UIView("ManipulatorView")]
    public sealed class ManipulatorView : BaseView<ManipulatorViewModel>
    {
        private const string PressedClass = "is-pressed";
        private const string FlashClass = "is-flash";

        private static readonly FixedTextWriter<(int X, int Y)> CoordWriter = WriteCoords;
        private static readonly FixedTextWriter<int> FpsWriter = WriteFps;
        private static readonly FixedTextWriter<long> DcWriter = WriteDrawCalls;

        [UQuery("crt-screen")] private VisualElement _crtScreen;
        [UQuery("crt-scanlines")] private VisualElement _crtScanlines;
        [UQuery("crt-axis-badge")] private Label _axisBadgeLabel;
        [UQuery("crt-coord-badge")] private Label _coordBadgeLabel;
        [UQuery("crt-readout")] private Label _readoutLabel;
        [UQuery("crt-fps-label")] private Label _fpsLabel;
        [UQuery("crt-dc-label")] private Label _dcLabel;

        [UQuery("key-up")] private Button _keyUp;
        [UQuery("key-down")] private Button _keyDown;
        [UQuery("key-left")] private Button _keyLeft;
        [UQuery("key-right")] private Button _keyRight;
        [UQuery("key-reset")] private Button _keyReset;
        [UQuery("btn-sim-list")] private Button _btnSimList;
        [UQuery("btn-cycle-3d-view")] private Button _btnCycle3D;

        [UQuery("glyph-up")] private VisualElement _glyphUp;
        [UQuery("glyph-down")] private VisualElement _glyphDown;
        [UQuery("glyph-left")] private VisualElement _glyphLeft;
        [UQuery("glyph-right")] private VisualElement _glyphRight;
        [UQuery("glyph-reset")] private VisualElement _glyphReset;
        [UQuery("glyph-sim-list")] private VisualElement _glyphSimList;
        [UQuery("glyph-cycle-3d")] private VisualElement _glyphCycle3D;

        private FixedTextSlot _coordSlot;
        private FixedTextSlot _fpsSlot;
        private FixedTextSlot _dcSlot;
        private IVisualElementScheduledItem _flashResetSchedule;
        private IVisualElementScheduledItem _spinSchedule;
        private int _lastResetCount;
        private string _lastBadge;
        private string _lastInstruction;
        private float _spinElapsed;

        public ManipulatorView(VisualElement root) : base(root)
        {
        }

        protected override void Bind()
        {
            if (_crtScanlines != null)
            {
                AddDisposable(new CrtScanlineEffect(_crtScanlines));
            }

            BindGlyph(_glyphUp, ManipulatorGlyphKind.ArrowUp);
            BindGlyph(_glyphDown, ManipulatorGlyphKind.ArrowDown);
            BindGlyph(_glyphLeft, ManipulatorGlyphKind.ArrowLeft);
            BindGlyph(_glyphRight, ManipulatorGlyphKind.ArrowRight);
            BindGlyph(_glyphReset, ManipulatorGlyphKind.ResetClockwise);
            BindGlyph(_glyphSimList, ManipulatorGlyphKind.SimulationsList);
            BindGlyph(_glyphCycle3D, ManipulatorGlyphKind.StageViews3D);

            if (_keyUp != null) Binder.Bind(_keyUp).ToHold(held => ViewModel.SetDirectionHeld(CraneMoveAxis.Up, held), PressedClass);
            if (_keyDown != null) Binder.Bind(_keyDown).ToHold(held => ViewModel.SetDirectionHeld(CraneMoveAxis.Down, held), PressedClass);
            if (_keyLeft != null) Binder.Bind(_keyLeft).ToHold(held => ViewModel.SetDirectionHeld(CraneMoveAxis.Left, held), PressedClass);
            if (_keyRight != null) Binder.Bind(_keyRight).ToHold(held => ViewModel.SetDirectionHeld(CraneMoveAxis.Right, held), PressedClass);
            if (_keyReset != null) Binder.Bind(_keyReset).ToClick(ViewModel.ResetCrane);
            if (_btnSimList != null) Binder.Bind(_btnSimList).ToClick(ViewModel.ToggleSimulationsList);
            if (_btnCycle3D != null) Binder.Bind(_btnCycle3D).ToClick(ViewModel.CycleStageView);

            _coordSlot = Binder.FixedSlot(_coordBadgeLabel, 14);
            _fpsSlot = Binder.FixedSlot(_fpsLabel, 10);
            _dcSlot = Binder.FixedSlot(_dcLabel, 10);

            _lastResetCount = ViewModel.CraneState.CurrentValue.ResetCount;
            Binder.ToData(ViewModel.CraneState, this, static (state, view) => view.RenderCraneState(state));
            Binder.ToData(ViewModel.Telemetry, this, static (telemetry, view) => view.RenderTelemetry(telemetry));
        }

        public override void Dispose()
        {
            _flashResetSchedule?.Pause();
            _spinSchedule?.Pause();
            base.Dispose();
        }

        private void BindGlyph(VisualElement target, ManipulatorGlyphKind kind)
        {
            if (target != null)
            {
                AddDisposable(new ManipulatorKeyGlyphEffect(target, kind));
            }
        }

        private void RenderCraneState(CraneStateDto state)
        {
            _coordSlot?.SetWritten((state.CoordX, state.CoordY), CoordWriter);

            if (_axisBadgeLabel != null && !string.Equals(_lastBadge, state.AxisBadge))
            {
                _lastBadge = state.AxisBadge;
                _axisBadgeLabel.text = state.AxisBadge ?? string.Empty;
                TriggerCrtFlash();
            }

            if (_readoutLabel != null && !string.Equals(_lastInstruction, state.Instruction))
            {
                _lastInstruction = state.Instruction;
                _readoutLabel.text = state.Instruction ?? string.Empty;
            }

            ApplyKeyHighlight(_keyUp, state.ActiveAxis == CraneMoveAxis.Up);
            ApplyKeyHighlight(_keyDown, state.ActiveAxis == CraneMoveAxis.Down);
            ApplyKeyHighlight(_keyLeft, state.ActiveAxis == CraneMoveAxis.Left);
            ApplyKeyHighlight(_keyRight, state.ActiveAxis == CraneMoveAxis.Right);

            if (state.ResetCount != _lastResetCount)
            {
                _lastResetCount = state.ResetCount;
                TriggerCrtFlash();
                TriggerResetSpin();
            }
        }

        private void RenderTelemetry(FrameTelemetryDto telemetry)
        {
            _fpsSlot?.SetWritten(Mathf.RoundToInt(telemetry.Fps), FpsWriter);
            _dcSlot?.SetWritten(telemetry.DrawCalls, DcWriter);
        }

        private static void ApplyKeyHighlight(Button btn, bool active)
        {
            if (btn == null)
            {
                return;
            }

            if (active)
            {
                btn.AddToClassList(PressedClass);
            }
            else
            {
                btn.RemoveFromClassList(PressedClass);
            }
        }

        private void TriggerCrtFlash()
        {
            if (_crtScreen == null)
            {
                return;
            }

            _crtScreen.AddToClassList(FlashClass);
            _flashResetSchedule?.Pause();
            _flashResetSchedule = _crtScreen.schedule.Execute(() => _crtScreen?.RemoveFromClassList(FlashClass)).StartingIn(220);
        }

        private void TriggerResetSpin()
        {
            if (_glyphReset == null)
            {
                return;
            }

            _spinElapsed = 0f;
            _spinSchedule?.Pause();
            _spinSchedule = _glyphReset.schedule.Execute(() =>
            {
                _spinElapsed += 0.016f;
                var t = Mathf.Clamp01(_spinElapsed / 0.36f);
                var eased = 1f - Mathf.Pow(1f - t, 3f);
                _glyphReset.style.rotate = new Rotate(Angle.Degrees(eased * 360f));
                if (t >= 1f)
                {
                    _glyphReset.style.rotate = new Rotate(Angle.Degrees(0f));
                    _spinSchedule?.Pause();
                }
            }).Every(16);
        }

        private static void WriteCoords(ref Utf16ValueStringBuilder sb, (int X, int Y) coords)
        {
            sb.Append("X:");
            AppendSignedTwoDigits(ref sb, coords.X);
            sb.Append(" Y:");
            AppendSignedTwoDigits(ref sb, coords.Y);
        }

        private static void AppendSignedTwoDigits(ref Utf16ValueStringBuilder sb, int value)
        {
            if (value < 0)
            {
                sb.Append('-');
                value = -value;
            }
            if (value > 99) value = 99;
            sb.Append((char)('0' + value / 10));
            sb.Append((char)('0' + value % 10));
        }

        private static void WriteFps(ref Utf16ValueStringBuilder sb, int fps)
        {
            sb.Append("FPS: ");
            sb.Append(fps);
        }

        private static void WriteDrawCalls(ref Utf16ValueStringBuilder sb, long dc)
        {
            sb.Append("DC: ");
            sb.Append(dc);
        }
    }
}
