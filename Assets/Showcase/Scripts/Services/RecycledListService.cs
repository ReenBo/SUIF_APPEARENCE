using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SUIF.API;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Data;

namespace SUIF.Showcase.Services
{
    public interface IRecycledListService : IShowcaseModuleService, IDisposable
    {
        RecycledNodeDto[] Nodes { get; }
        RecycledListCatalogDto Catalog { get; }
    }

    public sealed class RecycledListService : IRecycledListService
    {
        private readonly ScopedCatalogHandle<ShowcaseRecycledListCatalog, RecycledListCatalogDto> _catalogHandle;

        private RecycledNodeDto[] _nodes = Array.Empty<RecycledNodeDto>();
        private RecycledListCatalogDto _catalog;

        public bool IsLoaded => _catalogHandle.IsLoaded;
        public RecycledNodeDto[] Nodes => _nodes;
        public RecycledListCatalogDto Catalog => _catalog;

        public RecycledListService(IDataProvider dataProvider)
        {
            _catalogHandle = new ScopedCatalogHandle<ShowcaseRecycledListCatalog, RecycledListCatalogDto>(
                dataProvider,
                ShowcaseDataKeys.RecycledListCatalog,
                DataRetentionMode.ReleaseSourceAfterExtract);
        }

        public UniTask AcquireAsync(CancellationToken ct = default)
        {
            return _catalogHandle.AcquireAsync(OnCatalogLoaded, ct);
        }

        public void Release()
        {
            _catalogHandle.Release(OnCatalogUnloaded);
        }

        private void OnCatalogLoaded(RecycledListCatalogDto catalog)
        {
            _catalog = catalog;
            int count = catalog.DefaultNodeCount > 0 ? catalog.DefaultNodeCount : 0;
            int slotsPerPage = catalog.SlotsPerPage > 0 ? catalog.SlotsPerPage : 1;

            var buffer = count > 0 ? new RecycledNodeDto[count] : Array.Empty<RecycledNodeDto>();
            for (int i = 0; i < count; i++)
            {
                int slot = (i % slotsPerPage) + 1;
                bool isHot = (i % 4) == 0;
                float latency = catalog.BaseLatencyMs + (i % 4) * catalog.LatencyStepMs;
                buffer[i] = new RecycledNodeDto(
                    i + 1,
                    (byte)slot,
                    catalog.BaseAddress + (uint)i,
                    isHot ? RecycledNodeStatus.HotSwap : RecycledNodeStatus.Recycled,
                    latency);
            }

            _nodes = buffer;
        }

        private void OnCatalogUnloaded()
        {
            _catalog = default;
            _nodes = Array.Empty<RecycledNodeDto>();
        }

        public void Dispose()
        {
            _catalogHandle.Dispose();
            OnCatalogUnloaded();
        }
    }
}
