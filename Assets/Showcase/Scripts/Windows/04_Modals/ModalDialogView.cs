using Cysharp.Text;
using SUIF.Attributes;
using SUIF.Binding;
using SUIF.R3.Base;
using SUIF.R3.Extensions;
using SUIF.Showcase.Contracts;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Windows.Modals
{
    [UIView("ModalDialogView", SUIF.API.UILayer.Popups, UILoadingMode.Cached, false, true)]
    public sealed class ModalDialogView : BaseReactiveDataView<ModalDialogViewModel, ModalViewDto>
    {
        private static readonly FixedTextWriter<(string Prefix, int Depth)> DepthWriter = WriteDepth;

        [UQuery("modal-stack-counter")] private Label _stackCounter;
        [UQuery("modal-alert-title")] private Label _alertTitle;
        [UQuery("modal-body-message")] private Label _bodyMessage;
        [UQuery("btn-modal-push")] private Button _btnPush;
        [UQuery("btn-modal-cycle")] private Button _btnCycle;
        [UQuery("btn-modal-dismiss")] private Button _btnDismiss;
        [UQuery("btn-modal-close")] private Button _btnClose;

        private FixedTextSlot _stackCounterSlot;
        private FixedTextSlot _alertTitleSlot;
        private FixedTextSlot _bodyMessageSlot;

        public ModalDialogView(VisualElement root) : base(root)
        {
        }

        protected override void OnBind()
        {
            if (_btnPush != null) Binder.Bind(_btnPush).ToClick(ViewModel.PushSubPopup);
            if (_btnCycle != null) Binder.Bind(_btnCycle).ToClick(ViewModel.CyclePreset);
            if (_btnDismiss != null) Binder.Bind(_btnDismiss).ToClick(ViewModel.Dismiss);
            if (_btnClose != null) Binder.Bind(_btnClose).ToClick(ViewModel.Dismiss);

            _stackCounterSlot = Binder.FixedSlot(_stackCounter, 14);
            _alertTitleSlot = Binder.FixedSlot(_alertTitle, 40);
            _bodyMessageSlot = Binder.FixedSlot(_bodyMessage, 176);
        }

        protected override void RenderData(ModalViewDto dto)
        {
            _stackCounterSlot?.SetWritten((ViewModel.DepthPrefix, dto.Depth), DepthWriter);
            _alertTitleSlot?.SetText(dto.ActivePreset.Title);
            _bodyMessageSlot?.SetText(dto.ActivePreset.Body);
        }

        private static void WriteDepth(ref Utf16ValueStringBuilder sb, (string Prefix, int Depth) state)
        {
            sb.Append(state.Prefix);
            sb.Append(state.Depth);
        }
    }
}
