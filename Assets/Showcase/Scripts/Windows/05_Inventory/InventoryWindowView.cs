using SUIF.Attributes;
using SUIF.Binding;
using SUIF.Controls;
using SUIF.R3.Base;
using SUIF.R3.Extensions;
using SUIF.Showcase.Contracts;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Windows.Inventory
{
    [UIView("InventoryWindowView", SUIF.API.UILayer.Windows, UILoadingMode.Cached)]
    public sealed class InventoryWindowView : BaseReactiveDataView<InventoryWindowViewModel, InventoryViewDto>
    {
        private const string SelectedClass = "is-selected";

        [UQuery("inventory-slots-container")] private VisualElement _slotsContainer;
        [UQuery("inventory-inspector-icon")] private VisualElement _inspectorIcon;
        [UQuery("inventory-inspector-name")] private Label _inspectorName;
        [UQuery("inventory-inspector-rarity")] private Label _inspectorRarity;
        [UQuery("inventory-inspector-power")] private Label _inspectorPower;
        [UQuery("inventory-inspector-desc")] private Label _inspectorDesc;
        [UQuery("btn-inventory-modal-inspect")] private Button _btnModalInspect;
        [UQuery("btn-window-close")] private Button _btnClose;

        private FixedTextSlot _inspectorNameSlot;
        private FixedTextSlot _inspectorRaritySlot;
        private FixedTextSlot _inspectorPowerSlot;
        private FixedTextSlot _inspectorDescSlot;
        private FixedElementPool<Button> _slotPool;
        private int _lastSelectedIndex = -1;
        private int _renderedItemCount = -1;

        public InventoryWindowView(VisualElement root) : base(root)
        {
        }

        protected override void OnBind()
        {
            if (_btnModalInspect != null) Binder.Bind(_btnModalInspect).ToClick(ViewModel.InspectInModal);
            if (_btnClose != null) Binder.Bind(_btnClose).ToClick(ViewModel.Close);

            _inspectorNameSlot = Binder.FixedSlot(_inspectorName, 24);
            _inspectorRaritySlot = Binder.FixedSlot(_inspectorRarity, 16);
            _inspectorPowerSlot = Binder.FixedSlot(_inspectorPower, 16);
            _inspectorDescSlot = Binder.FixedSlot(_inspectorDesc, 96);

            RebuildOrRefreshSlots();
        }

        public override void Show()
        {
            base.Show();
            RebuildOrRefreshSlots();
            RenderData(ViewModel.State.CurrentValue);
        }

        protected override void RenderData(InventoryViewDto dto)
        {
            var formatter = ViewModel.Formatter;
            var item = ViewModel.GetCurrentItem();
            _inspectorNameSlot?.SetText(item.Name);
            _inspectorRaritySlot?.SetText(item.RarityBadge);
            _inspectorPowerSlot?.SetWritten(item, formatter.InventoryStat);
            _inspectorDescSlot?.SetText(item.Description);

            ApplyIcon(_inspectorIcon, item.Icon, item.EffectTint, ViewModel.SharedIconMaterial);

            if (_slotPool != null && _lastSelectedIndex != dto.SelectedIndex)
            {
                if (_lastSelectedIndex >= 0 && _lastSelectedIndex < _slotPool.Capacity)
                {
                    _slotPool.GetSlot(_lastSelectedIndex).RemoveFromClassList(SelectedClass);
                }

                if (dto.SelectedIndex >= 0 && dto.SelectedIndex < _slotPool.Capacity)
                {
                    _slotPool.GetSlot(dto.SelectedIndex).AddToClassList(SelectedClass);
                }

                _lastSelectedIndex = dto.SelectedIndex;
            }
        }

        private void RebuildOrRefreshSlots()
        {
            if (_slotsContainer == null)
            {
                return;
            }

            int itemCount = ViewModel.ItemCount;
            if (itemCount <= 0)
            {
                return;
            }

            if (_slotPool == null || _renderedItemCount != itemCount)
            {
                _slotPool?.Dispose();
                _slotsContainer.Clear();
                _slotPool = new FixedElementPool<Button>(_slotsContainer, itemCount, CreateInventorySlot);
                AddDisposable(_slotPool);
                _renderedItemCount = itemCount;
                _lastSelectedIndex = -1;
            }

            _slotPool.Render(itemCount, this, static (slot, index, view) => view.BindInventorySlot(slot, index));
        }

        private Button CreateInventorySlot(int index)
        {
            var slot = new Button(() => ViewModel.SelectSlot(index));
            slot.AddToClassList("fui-inventory-slot");

            var header = new VisualElement();
            header.AddToClassList("fui-inventory-slot__header");

            var codeLabel = CreateSlotLabel(10, "fui-inventory-slot__code");
            var weightLabel = CreateSlotLabel(10, "fui-inventory-slot__weight");
            header.Add(codeLabel);
            header.Add(weightLabel);

            var body = new VisualElement();
            body.AddToClassList("fui-inventory-slot__body");

            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            icon.AddToClassList("fui-inventory-slot__icon");

            var meta = new VisualElement { pickingMode = PickingMode.Ignore };
            meta.AddToClassList("fui-inventory-slot__meta");

            var nameLabel = CreateSlotLabel(24, "fui-inventory-slot__name");
            var typeLabel = CreateSlotLabel(14, "fui-inventory-slot__type");
            meta.Add(nameLabel);
            meta.Add(typeLabel);

            body.Add(icon);
            body.Add(meta);

            slot.Add(header);
            slot.Add(body);

            return slot;
        }

        private FixedSlotLabel CreateSlotLabel(int capacity, string className)
        {
            var label = new FixedSlotLabel { Capacity = capacity };
            label.AddToClassList(className);
            Binder.AddDisposable(label);
            return label;
        }

        private void BindInventorySlot(Button slot, int index)
        {
            var formatter = ViewModel.Formatter;
            var item = ViewModel.GetItem(index);
            var header = slot[0];
            ((FixedSlotLabel)header[0]).SetFixedText(item.DisplayCode);
            ((FixedSlotLabel)header[1]).SetFixedWritten(item.WeightKg, formatter.InventoryWeight);

            var body = slot[1];
            ApplyIcon(body[0], item.Icon, item.EffectTint, ViewModel.SharedIconMaterial);

            var meta = body[1];
            ((FixedSlotLabel)meta[0]).SetFixedText(item.Name);
            ((FixedSlotLabel)meta[1]).SetFixedText(item.Category);
        }

        private static void ApplyIcon(VisualElement element, Sprite sprite, Color tint, Material sharedMaterial)
        {
            if (element == null)
            {
                return;
            }

            if (sharedMaterial != null)
            {
                element.style.unityMaterial = sharedMaterial;
            }

            if (sprite != null)
            {
                element.style.backgroundImage = Background.FromSprite(sprite);
                element.style.unityBackgroundImageTintColor = tint;
            }
            else
            {
                element.style.backgroundImage = StyleKeyword.Null;
                element.style.unityBackgroundImageTintColor = StyleKeyword.Null;
            }
        }
    }
}
