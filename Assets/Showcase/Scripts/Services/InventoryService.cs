using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using global::R3;
using SUIF.API;
using SUIF.Common;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Data;
using UnityEngine;

namespace SUIF.Showcase.Services
{
    public interface IInventoryService : IShowcaseModuleService, IDisposable
    {
        int ItemCount { get; }
        Material SharedIconMaterial { get; }
        ReadOnlyReactiveProperty<InventoryViewDto> State { get; }
        InventoryItemDto GetItem(int index);
        bool TryGetItemById(string id, out InventoryItemDto item);
        void SelectSlot(int index);
        InventoryItemDto GetCurrentItem();
    }

    public sealed class InventoryService : IInventoryService
    {
        private readonly ScopedCatalogHandle<ShowcaseInventoryCatalog, InventoryCatalogDto> _catalogHandle;
        private readonly ReactiveProperty<InventoryViewDto> _state;

        private InventoryCatalogDto _catalog;

        public bool IsLoaded => _catalogHandle.IsLoaded;
        public int ItemCount => _catalog.Items != null ? _catalog.Items.Count : 0;
        public Material SharedIconMaterial => _catalog.SharedIconMaterial;
        public ReadOnlyReactiveProperty<InventoryViewDto> State => _state;

        public InventoryService(IDataProvider dataProvider)
        {
            _catalogHandle = new ScopedCatalogHandle<ShowcaseInventoryCatalog, InventoryCatalogDto>(
                dataProvider,
                ShowcaseDataKeys.InventoryCatalog,
                DataRetentionMode.RetainAsset);

            _state = new ReactiveProperty<InventoryViewDto>(new InventoryViewDto(0, 0f));
        }

        public UniTask AcquireAsync(CancellationToken ct = default)
        {
            return _catalogHandle.AcquireAsync(OnCatalogLoaded, ct);
        }

        public void Release()
        {
            _catalogHandle.Release(OnCatalogUnloaded);
        }

        public InventoryItemDto GetItem(int index)
        {
            if (_catalog.Items == null || index < 0 || index >= _catalog.Items.Count)
            {
                return default;
            }

            return _catalog.Items[index];
        }

        public bool TryGetItemById(string id, out InventoryItemDto item)
        {
            if (_catalog.Items != null)
            {
                return _catalog.Items.TryGet(id, out item);
            }

            item = default;
            return false;
        }

        public void SelectSlot(int index)
        {
            int count = ItemCount;
            if (index >= 0 && index < count)
            {
                _state.Value = new InventoryViewDto(index, _catalog.TotalWeightKg);
            }
        }

        public InventoryItemDto GetCurrentItem()
        {
            int count = ItemCount;
            if (count == 0)
            {
                return default;
            }

            int index = _state.Value.SelectedIndex % count;
            if (index < 0)
            {
                index += count;
            }

            return _catalog.Items[index];
        }

        private void OnCatalogLoaded(InventoryCatalogDto catalog)
        {
            _catalog = catalog;
            int selected = ItemCount > 0 ? Math.Clamp(_state.Value.SelectedIndex, 0, ItemCount - 1) : 0;
            _state.Value = new InventoryViewDto(selected, catalog.TotalWeightKg);
        }

        private void OnCatalogUnloaded()
        {
            _catalog = default;
        }

        public void Dispose()
        {
            _catalogHandle.Dispose();
            _catalog = default;
            _state.Dispose();
        }
    }
}
