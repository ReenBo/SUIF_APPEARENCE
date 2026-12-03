using System;
using System.Collections.Generic;
using SUIF.Base;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Services;

namespace SUIF.Showcase.RetroCrane
{
    public sealed class SimulationsListViewModel : BaseViewModel
    {
        private readonly ICraneManipulatorService _craneService;
        private readonly IRetroCraneStageService _stageService;

        public IReadOnlyList<string> Items { get; } = Array.Empty<string>();
        public RetroCraneCatalogDto Catalog => _craneService.Catalog;

        public SimulationsListViewModel(
            ICraneManipulatorService craneService,
            IRetroCraneStageService stageService)
        {
            _craneService = craneService ?? throw new ArgumentNullException(nameof(craneService));
            _stageService = stageService ?? throw new ArgumentNullException(nameof(stageService));
        }

        public void Close()
        {
            _stageService.CloseSimulationsList();
        }
    }
}
