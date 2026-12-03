using SUIF.API;
using SUIF.Attributes;
using SUIF.Base;
using SUIF.R3.Extensions;
using UnityEngine.UIElements;

namespace SUIF.Showcase.RetroCrane
{
    [UIView("RetroCraneHudView", UILayer.Screens, UILoadingMode.Cached)]
    public sealed class RetroCraneHudView : BaseView<RetroCraneHudViewModel>
    {
        [UQuery("btn-back-to-hub")] private Button _backButton;
        [UQuery("hud-scene-badge")] private Label _badgeLabel;
        [UQuery("hud-scene-title")] private Label _titleLabel;
        [UQuery("hud-scene-hint")] private Label _hintLabel;

        public RetroCraneHudView(VisualElement root) : base(root)
        {
        }

        protected override void Bind()
        {
            if (_backButton != null)
            {
                Binder.Bind(_backButton).ToClick(ViewModel.ReturnToHub);
            }

            ApplyCatalogTexts();
        }

        public override void Show()
        {
            base.Show();
            ApplyCatalogTexts();
        }

        private void ApplyCatalogTexts()
        {
            var catalog = ViewModel.Catalog;
            if (_backButton != null && !string.IsNullOrEmpty(catalog.BackButtonLabel))
            {
                _backButton.text = catalog.BackButtonLabel;
            }
            if (_badgeLabel != null && !string.IsNullOrEmpty(catalog.SceneBadgeLabel))
            {
                _badgeLabel.text = catalog.SceneBadgeLabel;
            }
            if (_titleLabel != null && !string.IsNullOrEmpty(catalog.SceneTitle))
            {
                _titleLabel.text = catalog.SceneTitle;
            }
            if (_hintLabel != null && !string.IsNullOrEmpty(catalog.SceneHint))
            {
                _hintLabel.text = catalog.SceneHint;
            }
        }
    }
}
