using System.Collections;
using SUIF.API;
using SUIF.Attributes;
using SUIF.Base;
using SUIF.R3.Extensions;
using UnityEngine.UIElements;

namespace SUIF.Showcase.RetroCrane
{
    [UIView("SimulationsListView", UILayer.Windows, UILoadingMode.Cached)]
    public sealed class SimulationsListView : BaseView<SimulationsListViewModel>
    {
        [UQuery("sim-list-title")] private Label _titleLabel;
        [UQuery("sim-list-empty")] private Label _emptyLabel;
        [UQuery("simulations-list-view")] private ListView _listView;
        [UQuery("btn-sim-close")] private Button _closeButton;

        public SimulationsListView(VisualElement root) : base(root)
        {
        }

        protected override void Bind()
        {
            if (_closeButton != null)
            {
                Binder.Bind(_closeButton).ToClick(ViewModel.Close);
            }

            if (_listView != null)
            {
                _listView.makeItem = static () => new Label();
                _listView.bindItem = (element, index) =>
                {
                    if (element is Label label && index >= 0 && index < ViewModel.Items.Count)
                    {
                        label.text = ViewModel.Items[index];
                    }
                };
                _listView.itemsSource = (IList)ViewModel.Items;
                _listView.RefreshItems();
            }

            RefreshView();
        }

        public override void Show()
        {
            base.Show();
            RefreshView();
        }

        private void RefreshView()
        {
            var catalog = ViewModel.Catalog;
            if (_titleLabel != null && !string.IsNullOrEmpty(catalog.SimulationsListTitle))
            {
                _titleLabel.text = catalog.SimulationsListTitle;
            }
            if (_emptyLabel != null)
            {
                if (!string.IsNullOrEmpty(catalog.SimulationsListEmptyLabel))
                {
                    _emptyLabel.text = catalog.SimulationsListEmptyLabel;
                }
                _emptyLabel.style.display = ViewModel.Items.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
    }
}
