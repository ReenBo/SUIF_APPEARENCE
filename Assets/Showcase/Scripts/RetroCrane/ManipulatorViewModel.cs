using System;
using Cysharp.Threading.Tasks;
using global::R3;
using SUIF.Base;
using SUIF.Showcase.Benchmark;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Services;

namespace SUIF.Showcase.RetroCrane
{
    public sealed class ManipulatorViewModel : BaseViewModel
    {
        private readonly ICraneManipulatorService _craneService;
        private readonly IRetroCraneStageService _stageService;
        private readonly BenchmarkTelemetryService _telemetryService;

        public ReadOnlyReactiveProperty<CraneStateDto> CraneState => _craneService.State;
        public ReadOnlyReactiveProperty<FrameTelemetryDto> Telemetry => _telemetryService.Telemetry;

        public ManipulatorViewModel(
            ICraneManipulatorService craneService,
            IRetroCraneStageService stageService,
            BenchmarkTelemetryService telemetryService)
        {
            _craneService = craneService ?? throw new ArgumentNullException(nameof(craneService));
            _stageService = stageService ?? throw new ArgumentNullException(nameof(stageService));
            _telemetryService = telemetryService ?? throw new ArgumentNullException(nameof(telemetryService));
        }

        public void SetDirectionHeld(CraneMoveAxis axis, bool held)
        {
            _craneService.SetDirectionHeld(axis, held);
        }

        public void ResetCrane()
        {
            _craneService.Reset();
        }

        public void ToggleSimulationsList()
        {
            _stageService.ToggleSimulationsListAsync().Forget();
        }

        public void CycleStageView()
        {
            _stageService.CycleStageViewAsync().Forget();
        }
    }
}
