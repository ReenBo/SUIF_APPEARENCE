using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SUIF.API;

namespace SUIF.Showcase.Services
{
    public interface IShowcasePreloadable
    {
        UniTask PreloadAsync(CancellationToken ct = default);
    }

    public interface IShowcaseModuleService
    {
        bool IsLoaded { get; }
        UniTask AcquireAsync(CancellationToken ct = default);
        void Release();
    }

    public sealed class ScopedCatalogHandle<TAsset, TDto> : IDisposable
        where TAsset : UnityEngine.Object, IDtoSource<TDto>
    {
        private readonly IDataProvider _dataProvider;
        private readonly string _key;
        private readonly DataRetentionMode _retentionMode;

        private IDataLease<TDto> _lease;
        private UniTask _loadingTask;
        private bool _isLoading;
        private int _refCount;
        private bool _disposed;

        public bool IsLoaded => _lease != null && !_lease.IsReleased;
        public TDto Data => _lease != null ? _lease.Data : default;

        public ScopedCatalogHandle(
            IDataProvider dataProvider,
            string key,
            DataRetentionMode retentionMode)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
            _key = key ?? throw new ArgumentNullException(nameof(key));
            _retentionMode = retentionMode;
        }

        public async UniTask AcquireAsync(Action<TDto> onFirstLoaded, CancellationToken ct = default)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ScopedCatalogHandle<TAsset, TDto>));
            }

            ct.ThrowIfCancellationRequested();

            if (IsLoaded)
            {
                _refCount++;
                return;
            }

            if (_isLoading)
            {
                await _loadingTask.AttachExternalCancellation(ct);
                if (IsLoaded)
                {
                    _refCount++;
                }

                return;
            }

            _isLoading = true;
            _loadingTask = LoadInternalAsync(onFirstLoaded).Preserve();
            try
            {
                await _loadingTask.AttachExternalCancellation(ct);
            }
            finally
            {
                _isLoading = false;
            }

            _refCount++;
        }

        public void Release(Action onUnloaded = null)
        {
            if (_disposed || _refCount <= 0)
            {
                return;
            }

            _refCount--;
            if (_refCount > 0)
            {
                return;
            }

            onUnloaded?.Invoke();
            _lease?.Dispose();
            _lease = null;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _refCount = 0;
            _lease?.Dispose();
            _lease = null;
        }

        private async UniTask LoadInternalAsync(Action<TDto> onFirstLoaded)
        {
            var lease = await _dataProvider.AcquireAsync<TAsset, TDto>(_key, _retentionMode, CancellationToken.None);
            if (_disposed)
            {
                lease.Dispose();
                return;
            }

            _lease = lease;
            onFirstLoaded?.Invoke(lease.Data);
        }
    }
}
