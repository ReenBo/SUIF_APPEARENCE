using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using global::R3;
using ObservableCollections;
using SUIF.API;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Data;

namespace SUIF.Showcase.Services
{
    public interface ICounterService : IShowcaseModuleService, IDisposable
    {
        string ValueFormat { get; }
        ReadOnlyReactiveProperty<CounterViewDto> State { get; }
        ObservableList<int> History { get; }
        void UpdateCounter(int delta);
        void ResetCounter();
    }

    public sealed class CounterService : ICounterService
    {
        private readonly ScopedCatalogHandle<ShowcaseCounterCatalog, CounterCatalogDto> _catalogHandle;
        private readonly ReactiveProperty<CounterViewDto> _state;

        private CounterCatalogDto _catalog;
        private bool _initializedFromCatalog;

        public bool IsLoaded => _catalogHandle.IsLoaded;
        public string ValueFormat => _catalog.ValueFormat;
        public ReadOnlyReactiveProperty<CounterViewDto> State => _state;
        public ObservableList<int> History { get; } = new();

        public CounterService(IDataProvider dataProvider)
        {
            _catalogHandle = new ScopedCatalogHandle<ShowcaseCounterCatalog, CounterCatalogDto>(
                dataProvider,
                ShowcaseDataKeys.CounterCatalog,
                DataRetentionMode.ReleaseSourceAfterExtract);

            _state = new ReactiveProperty<CounterViewDto>(new CounterViewDto(0, 0));
        }

        public UniTask AcquireAsync(CancellationToken ct = default)
        {
            return _catalogHandle.AcquireAsync(OnCatalogLoaded, ct);
        }

        public void Release()
        {
            _catalogHandle.Release(OnCatalogUnloaded);
        }

        public void UpdateCounter(int delta)
        {
            int nextValue = _state.Value.CurrentValue + delta;
            History.Add(nextValue);

            int maxHistory = _catalog.MaxHistory > 0 ? _catalog.MaxHistory : 7;
            while (History.Count > maxHistory)
            {
                History.RemoveAt(0);
            }

            _state.Value = new CounterViewDto(nextValue, History.Count);
        }

        public void ResetCounter()
        {
            History.Clear();
            History.Add(0);
            _state.Value = new CounterViewDto(0, History.Count);
        }

        private void OnCatalogLoaded(CounterCatalogDto catalog)
        {
            _catalog = catalog;
            if (!_initializedFromCatalog)
            {
                History.Clear();
                if (catalog.InitialHistory != null)
                {
                    for (int i = 0; i < catalog.InitialHistory.Length; i++)
                    {
                        History.Add(catalog.InitialHistory[i]);
                    }
                }

                _state.Value = new CounterViewDto(catalog.InitialValue, History.Count);
                _initializedFromCatalog = true;
            }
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
