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
    public interface ILifecycleMonitorService : IShowcaseModuleService, IDisposable
    {
        ReadOnlyReactiveProperty<LifecycleViewDto> State { get; }
        ObservableList<LifecycleLogEntryDto> Logs { get; }
        void TriggerStage(LifecycleStageId stage);
    }

    public sealed class LifecycleMonitorService : ILifecycleMonitorService
    {
        private readonly ScopedCatalogHandle<ShowcaseLifecycleCatalog, LifecycleCatalogDto> _catalogHandle;
        private readonly ReactiveProperty<LifecycleViewDto> _state;

        private LifecycleCatalogDto _catalog;
        private bool _initializedFromCatalog;

        public bool IsLoaded => _catalogHandle.IsLoaded;
        public ReadOnlyReactiveProperty<LifecycleViewDto> State => _state;
        public ObservableList<LifecycleLogEntryDto> Logs { get; } = new();

        public LifecycleMonitorService(IDataProvider dataProvider)
        {
            _catalogHandle = new ScopedCatalogHandle<ShowcaseLifecycleCatalog, LifecycleCatalogDto>(
                dataProvider,
                ShowcaseDataKeys.LifecycleCatalog,
                DataRetentionMode.ReleaseSourceAfterExtract);

            _state = new ReactiveProperty<LifecycleViewDto>(new LifecycleViewDto(LifecycleStageId.Initialize, 0));
        }

        public UniTask AcquireAsync(CancellationToken ct = default)
        {
            return _catalogHandle.AcquireAsync(OnCatalogLoaded, ct);
        }

        public void Release()
        {
            _catalogHandle.Release(OnCatalogUnloaded);
        }

        public void TriggerStage(LifecycleStageId stage)
        {
            var now = DateTime.UtcNow;
            string message = string.Empty;
            if (_catalog.TransitionMessages != null)
            {
                _catalog.TransitionMessages.TryGet(stage, out message);
            }

            Logs.Insert(0, new LifecycleLogEntryDto(
                now.Hour,
                now.Minute,
                now.Second,
                now.Millisecond / 10,
                stage,
                message ?? string.Empty));

            int maxLogs = _catalog.MaxLogs > 0 ? _catalog.MaxLogs : 10;
            while (Logs.Count > maxLogs)
            {
                Logs.RemoveAt(Logs.Count - 1);
            }

            _state.Value = new LifecycleViewDto(stage, Logs.Count);
        }

        private void OnCatalogLoaded(LifecycleCatalogDto catalog)
        {
            _catalog = catalog;
            if (!_initializedFromCatalog && catalog.InitialLogs != null)
            {
                for (int i = 0; i < catalog.InitialLogs.Length; i++)
                {
                    Logs.Add(catalog.InitialLogs[i]);
                }

                _initializedFromCatalog = true;
            }

            var stage = Logs.Count > 0 ? Logs[0].Stage : LifecycleStageId.Initialize;
            _state.Value = new LifecycleViewDto(stage, Logs.Count);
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
