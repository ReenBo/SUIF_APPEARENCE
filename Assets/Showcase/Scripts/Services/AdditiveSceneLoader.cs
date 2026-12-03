using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace SUIF.Showcase.Services
{
    public interface IAdditiveSceneLoader : IDisposable
    {
        bool IsSceneLoaded { get; }
        UniTask LoadAdditiveSceneAsync(string sceneKey, CancellationToken ct = default);
        UniTask UnloadAdditiveSceneAsync(CancellationToken ct = default);
    }

    public sealed class AddressablesAdditiveSceneLoader : IAdditiveSceneLoader
    {
        private readonly LifetimeScope _parentScope;
        private AsyncOperationHandle<SceneInstance> _sceneHandle;
        private bool _hasSceneHandle;
        private Camera _suspendedOverlayCamera;

        public bool IsSceneLoaded => _hasSceneHandle;

        public AddressablesAdditiveSceneLoader(LifetimeScope parentScope = null)
        {
            _parentScope = parentScope;
        }

        public async UniTask LoadAdditiveSceneAsync(string sceneKey, CancellationToken ct = default)
        {
            if (_hasSceneHandle)
            {
                return;
            }

            SuspendOverlayMainCamera();

            AsyncOperationHandle<SceneInstance> handle;
            using (_parentScope != null ? LifetimeScope.EnqueueParent(_parentScope) : default)
            {
                handle = UnityEngine.AddressableAssets.Addressables.LoadSceneAsync(sceneKey, LoadSceneMode.Additive, true);
                _sceneHandle = handle;
                _hasSceneHandle = true;
                while (!handle.IsDone)
                {
                    await UniTask.Yield(PlayerLoopTiming.Update, ct);
                }
            }

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                _hasSceneHandle = false;
                RestoreOverlayMainCamera();
                throw new InvalidOperationException($"Failed to load additive scene '{sceneKey}': {handle.OperationException}");
            }
        }

        public async UniTask UnloadAdditiveSceneAsync(CancellationToken ct = default)
        {
            if (!_hasSceneHandle)
            {
                RestoreOverlayMainCamera();
                return;
            }

            var handle = _sceneHandle;
            _hasSceneHandle = false;

            try
            {
                if (handle.IsValid())
                {
                    var unloadHandle = UnityEngine.AddressableAssets.Addressables.UnloadSceneAsync(handle, true);
                    while (!unloadHandle.IsDone)
                    {
                        await UniTask.Yield(PlayerLoopTiming.Update, ct);
                    }
                }
            }
            finally
            {
                RestoreOverlayMainCamera();
            }
        }

        public void Dispose()
        {
            if (_hasSceneHandle && _sceneHandle.IsValid())
            {
                UnityEngine.AddressableAssets.Addressables.UnloadSceneAsync(_sceneHandle, true);
            }
            _hasSceneHandle = false;
            RestoreOverlayMainCamera();
        }

        private void SuspendOverlayMainCamera()
        {
            var mainCam = Camera.main;
            if (mainCam != null && mainCam.enabled)
            {
                _suspendedOverlayCamera = mainCam;
                _suspendedOverlayCamera.enabled = false;
            }
        }

        private void RestoreOverlayMainCamera()
        {
            if (_suspendedOverlayCamera != null)
            {
                _suspendedOverlayCamera.enabled = true;
                _suspendedOverlayCamera = null;
            }
        }
    }
}
