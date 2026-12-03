using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SUIF.API;
using SUIF.Showcase.Data;
using UnityEditor;

namespace SUIF.Showcase.Tests
{
    internal sealed class InMemoryTestDataProvider : IDataProvider
    {
        private sealed class Entry
        {
            public Func<object> SourceFactory;
            public object CachedDto;
            public int RefCount;
            public bool IsLoaded;
            public DataRetentionMode RetentionMode;
        }

        private sealed class Lease<TDto> : IDataLease<TDto>
        {
            private readonly InMemoryTestDataProvider _owner;
            private readonly string _key;
            private readonly TDto _data;
            private bool _released;

            public string Key => _key;
            public TDto Data => _data;
            public bool IsReleased => _released || _owner._disposed;

            public Lease(InMemoryTestDataProvider owner, string key, TDto data)
            {
                _owner = owner;
                _key = key;
                _data = data;
            }

            public void Dispose()
            {
                if (_released)
                {
                    return;
                }

                _released = true;
                _owner.Release(_key);
            }
        }

        private readonly Dictionary<string, Entry> _entries = new(StringComparer.Ordinal);
        private bool _disposed;

        public static InMemoryTestDataProvider CreateFromProjectAssets()
        {
            var provider = new InMemoryTestDataProvider();
            provider.RegisterAsset<ShowcaseHubCatalog>(ShowcaseDataKeys.HubCatalog, "Assets/Showcase/Data/ShowcaseHubCatalog.asset");
            provider.RegisterAsset<ShowcaseFrameCatalog>(ShowcaseDataKeys.FrameCatalog, "Assets/Showcase/Data/ShowcaseFrameCatalog.asset");
            provider.RegisterAsset<ShowcaseTahoeCatalog>(ShowcaseDataKeys.TahoeCatalog, "Assets/Showcase/Data/ShowcaseTahoeCatalog.asset");
            provider.RegisterAsset<ShowcaseInventoryCatalog>(ShowcaseDataKeys.InventoryCatalog, "Assets/Showcase/Data/ShowcaseInventoryCatalog.asset");
            provider.RegisterAsset<ShowcaseModalsCatalog>(ShowcaseDataKeys.ModalsCatalog, "Assets/Showcase/Data/ShowcaseModalsCatalog.asset");
            provider.RegisterAsset<ShowcaseLifecycleCatalog>(ShowcaseDataKeys.LifecycleCatalog, "Assets/Showcase/Data/ShowcaseLifecycleCatalog.asset");
            provider.RegisterAsset<ShowcaseCounterCatalog>(ShowcaseDataKeys.CounterCatalog, "Assets/Showcase/Data/ShowcaseCounterCatalog.asset");
            provider.RegisterAsset<ShowcaseRecycledListCatalog>(ShowcaseDataKeys.RecycledListCatalog, "Assets/Showcase/Data/ShowcaseRecycledListCatalog.asset");
            provider.RegisterAsset<ShowcaseRetroCraneCatalog>(ShowcaseDataKeys.RetroCraneCatalog, "Assets/Showcase/Data/ShowcaseRetroCraneCatalog.asset");
            return provider;
        }

        public void RegisterAsset<TAsset>(string key, string assetPath) where TAsset : UnityEngine.Object
        {
            _entries[key] = new Entry
            {
                SourceFactory = () => AssetDatabase.LoadAssetAtPath<TAsset>(assetPath)
            };
        }

        public void RegisterInstance<TAsset>(string key, TAsset asset) where TAsset : UnityEngine.Object
        {
            _entries[key] = new Entry
            {
                SourceFactory = () => asset
            };
        }

        public UniTask<IDataLease<TDto>> AcquireAsync<TAsset, TDto>(
            string key,
            DataRetentionMode retentionMode = DataRetentionMode.RetainAsset,
            CancellationToken ct = default)
            where TAsset : UnityEngine.Object, IDtoSource<TDto>
        {
            return AcquireAsync<TAsset, TDto>(key, static asset => asset.CreateDto(), retentionMode, ct);
        }

        public UniTask<IDataLease<TDto>> AcquireAsync<TAsset, TDto>(
            string key,
            Func<TAsset, TDto> projector,
            DataRetentionMode retentionMode = DataRetentionMode.RetainAsset,
            CancellationToken ct = default)
            where TAsset : UnityEngine.Object
        {
            ct.ThrowIfCancellationRequested();
            if (!_entries.TryGetValue(key, out var entry))
            {
                throw new InvalidOperationException($"Test data key not registered: {key}");
            }

            if (!entry.IsLoaded)
            {
                var asset = entry.SourceFactory() as TAsset;
                if (asset == null)
                {
                    throw new InvalidOperationException($"Failed to load test asset for key: {key}");
                }

                entry.CachedDto = projector(asset);
                entry.RetentionMode = retentionMode;
                entry.IsLoaded = true;
            }

            entry.RefCount++;
            return UniTask.FromResult<IDataLease<TDto>>(new Lease<TDto>(this, key, (TDto)entry.CachedDto));
        }

        public bool TryGetLoaded<TDto>(string key, out TDto data)
        {
            if (_entries.TryGetValue(key, out var entry) && entry.IsLoaded && entry.CachedDto is TDto typed)
            {
                data = typed;
                return true;
            }

            data = default;
            return false;
        }

        public int GetRefCount(string key)
        {
            return _entries.TryGetValue(key, out var entry) ? entry.RefCount : 0;
        }

        public void ReleaseAll()
        {
            foreach (var pair in _entries)
            {
                pair.Value.RefCount = 0;
                pair.Value.IsLoaded = false;
                pair.Value.CachedDto = null;
            }
        }

        private void Release(string key)
        {
            if (_disposed || !_entries.TryGetValue(key, out var entry))
            {
                return;
            }

            if (entry.RefCount > 0)
            {
                entry.RefCount--;
            }

            if (entry.RefCount == 0)
            {
                entry.IsLoaded = false;
                entry.CachedDto = null;
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            ReleaseAll();
        }
    }
}
