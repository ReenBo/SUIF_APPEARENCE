using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using global::R3;
using SUIF.API;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Data;

namespace SUIF.Showcase.Services
{
    public interface IModalStateService : IShowcaseModuleService, IDisposable
    {
        string DepthPrefix { get; }
        ReadOnlyReactiveProperty<ModalViewDto> State { get; }
        void PushSubPopup();
        void CyclePreset();
    }

    public sealed class ModalStateService : IModalStateService
    {
        private readonly ScopedCatalogHandle<ShowcaseModalsCatalog, ModalsCatalogDto> _catalogHandle;
        private readonly ReactiveProperty<ModalViewDto> _state;

        private ModalsCatalogDto _catalog;

        public bool IsLoaded => _catalogHandle.IsLoaded;
        public string DepthPrefix => _catalog.DepthPrefix ?? string.Empty;
        public ReadOnlyReactiveProperty<ModalViewDto> State => _state;

        public ModalStateService(IDataProvider dataProvider)
        {
            _catalogHandle = new ScopedCatalogHandle<ShowcaseModalsCatalog, ModalsCatalogDto>(
                dataProvider,
                ShowcaseDataKeys.ModalsCatalog,
                DataRetentionMode.ReleaseSourceAfterExtract);

            _state = new ReactiveProperty<ModalViewDto>(new ModalViewDto(1, 0, default));
        }

        public UniTask AcquireAsync(CancellationToken ct = default)
        {
            return _catalogHandle.AcquireAsync(OnCatalogLoaded, ct);
        }

        public void Release()
        {
            _catalogHandle.Release(OnCatalogUnloaded);
        }

        public void PushSubPopup()
        {
            var current = _state.Value;
            int nextPresetIndex = GetNextPresetIndex(current.PresetIndex);
            _state.Value = new ModalViewDto(current.Depth + 1, nextPresetIndex, GetPresetAt(nextPresetIndex));
        }

        public void CyclePreset()
        {
            var current = _state.Value;
            int nextPresetIndex = GetNextPresetIndex(current.PresetIndex);
            _state.Value = new ModalViewDto(current.Depth, nextPresetIndex, GetPresetAt(nextPresetIndex));
        }

        private int GetNextPresetIndex(int currentIndex)
        {
            int count = _catalog.Presets != null ? _catalog.Presets.Count : 0;
            if (count <= 0)
            {
                return 0;
            }

            return (currentIndex + 1) % count;
        }

        private ModalPresetDto GetPresetAt(int index)
        {
            int count = _catalog.Presets != null ? _catalog.Presets.Count : 0;
            if (count <= 0)
            {
                return default;
            }

            int safeIndex = index % count;
            if (safeIndex < 0)
            {
                safeIndex += count;
            }

            return _catalog.Presets[safeIndex];
        }

        private void OnCatalogLoaded(ModalsCatalogDto catalog)
        {
            _catalog = catalog;
            int index = _state.Value.PresetIndex;
            _state.Value = new ModalViewDto(_state.Value.Depth, index, GetPresetAt(index));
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
