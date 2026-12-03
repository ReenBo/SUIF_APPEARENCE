using System;
using Cysharp.Threading.Tasks;
using SUIF.Base;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Services;

namespace SUIF.Showcase.RetroCrane
{
    public sealed class RetroCraneHudViewModel : BaseViewModel
    {
        private readonly IHubNavigationService _hubNavigation;
        private readonly ICraneManipulatorService _craneService;

        public RetroCraneCatalogDto Catalog => _craneService.Catalog;

        public RetroCraneHudViewModel(
            IHubNavigationService hubNavigation,
            ICraneManipulatorService craneService)
        {
            _hubNavigation = hubNavigation ?? throw new ArgumentNullException(nameof(hubNavigation));
            _craneService = craneService ?? throw new ArgumentNullException(nameof(craneService));
        }

        public void ReturnToHub()
        {
            _hubNavigation.ReturnToHubAsync().Forget();
        }
    }
}
