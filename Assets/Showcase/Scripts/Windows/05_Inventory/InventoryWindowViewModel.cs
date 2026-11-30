using System;
using global::R3;
using SUIF.API;
using SUIF.Base;
using SUIF.R3.Base;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Formatting;
using SUIF.Showcase.Frame;
using SUIF.Showcase.Services;
using UnityEngine;

namespace SUIF.Showcase.Windows.Inventory
{
    public sealed class InventoryWindowViewModel : BaseViewModel, IReactiveDataViewModel<InventoryViewDto>
    {
        private readonly ShowcaseFrameViewModel _frameViewModel;
        private readonly IInventoryService _inventoryService;

        public IShowcaseTextFormatter Formatter { get; }
        public int ItemCount => _inventoryService.ItemCount;
        public Material SharedIconMaterial => _inventoryService.SharedIconMaterial;
        public ReadOnlyReactiveProperty<InventoryViewDto> State => _inventoryService.State;
        public Observable<InventoryViewDto> Data => _inventoryService.State;

        public InventoryWindowViewModel(
            IUIFlow uiFlow,
            ShowcaseFrameViewModel frameViewModel,
            IInventoryService inventoryService,
            IShowcaseTextFormatter formatter)
        {
            _ = uiFlow;
            _frameViewModel = frameViewModel ?? throw new ArgumentNullException(nameof(frameViewModel));
            _inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
            Formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
        }

        public InventoryItemDto GetItem(int index)
        {
            return _inventoryService.GetItem(index);
        }

        public void SelectSlot(int index)
        {
            _inventoryService.SelectSlot(index);
        }

        public void InspectInModal()
        {
            _frameViewModel.OpenModal();
        }

        public void Close()
        {
            _frameViewModel.CloseBaseWindow();
        }

        public InventoryItemDto GetCurrentItem()
        {
            return _inventoryService.GetCurrentItem();
        }
    }
}
