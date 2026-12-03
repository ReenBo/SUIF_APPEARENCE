using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SUIF.API;
using SUIF.Showcase.Services;
using SUIF.VContainer;
using SUIF.ViewSystems;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SUIF.Showcase.RetroCrane
{
    public sealed class RetroCraneSceneScope : LifetimeScope
    {
        [SerializeField] private WorldSpaceUISurface _manipulatorSurface;
        [SerializeField] private WorldSpaceUISurface _stage3DSurface;
        [SerializeField] private CraneRigController _craneRig;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterSceneUISurfaces(transform);

            if (_craneRig != null)
            {
                builder.RegisterComponent(_craneRig);
            }

            builder.RegisterInstance(new RetroCraneSurfaceTargets(
                _manipulatorSurface,
                _stage3DSurface));

            builder.RegisterEntryPoint<RetroCraneSceneEntryPoint>();
        }
    }

    internal sealed class RetroCraneSurfaceTargets
    {
        public readonly WorldSpaceUISurface ManipulatorSurface;
        public readonly WorldSpaceUISurface Stage3DSurface;

        public RetroCraneSurfaceTargets(
            WorldSpaceUISurface manipulatorSurface,
            WorldSpaceUISurface stage3DSurface)
        {
            ManipulatorSurface = manipulatorSurface;
            Stage3DSurface = stage3DSurface;
        }
    }

    internal sealed class RetroCraneSceneEntryPoint : IAsyncStartable, IDisposable
    {
        private readonly IUIFlow _uiFlow;
        private readonly RetroCraneSurfaceTargets _targets;
        private readonly ICraneManipulatorService _craneService;
        private readonly IRetroCraneStageService _stageService;
        private readonly CancellationTokenSource _cts = new();
        private bool _acquired;

        public RetroCraneSceneEntryPoint(
            IUIFlow uiFlow,
            RetroCraneSurfaceTargets targets,
            ICraneManipulatorService craneService,
            IRetroCraneStageService stageService)
        {
            _uiFlow = uiFlow ?? throw new ArgumentNullException(nameof(uiFlow));
            _targets = targets ?? throw new ArgumentNullException(nameof(targets));
            _craneService = craneService ?? throw new ArgumentNullException(nameof(craneService));
            _stageService = stageService ?? throw new ArgumentNullException(nameof(stageService));
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellation, _cts.Token);
            var ct = linked.Token;

            _stageService.RegisterStageSurface(_targets.Stage3DSurface);

            await _craneService.AcquireAsync(ct);
            _acquired = true;

            if (_targets.ManipulatorSurface != null)
            {
                await _uiFlow.OpenAsync<ManipulatorView>(_targets.ManipulatorSurface, ct);
            }
        }

        public void Dispose()
        {
            _cts.Cancel();
            _cts.Dispose();
            _stageService.UnregisterStageSurface();

            if (_acquired)
            {
                _craneService.Release();
                _acquired = false;
            }
        }
    }
}
