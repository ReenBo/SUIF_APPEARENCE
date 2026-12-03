using SUIF.Addressables;
using SUIF.API;
using SUIF.Showcase.Benchmark;
using SUIF.Showcase.Common;
using SUIF.Showcase.Formatting;
using SUIF.Showcase.Frame;
using SUIF.Showcase.Hub;
using SUIF.Showcase.RetroCrane;
using SUIF.Showcase.Services;
using SUIF.Showcase.Tahoe;
using SUIF.Showcase.Windows.Counter;
using SUIF.Showcase.Windows.Inventory;
using SUIF.Showcase.Windows.Lifecycle;
using SUIF.Showcase.Windows.Modals;
using SUIF.Showcase.Windows.RecycledList;
using SUIF.Showcase.Windows.ThemeMatrix;
using SUIF.VContainer;
using SUIF.ViewSystems;
using UnityEngine;
using UnityEngine.Serialization;
using VContainer;
using VContainer.Unity;

namespace SUIF.Showcase
{
    public sealed class ShowcaseLifetimeScope : SUIFLifetimeScope
    {
        [FormerlySerializedAs("_sceneUiRoot")]
        [SerializeField] private OverlayUISurface _sceneOverlaySurface;

        protected override void Configure(IContainerBuilder builder)
        {
            if (_sceneOverlaySurface != null)
            {
                builder.RegisterUISurface(_sceneOverlaySurface);
            }
            else
            {
                var found = FindAnyObjectByType<OverlayUISurface>();
                if (found != null)
                {
                    builder.RegisterUISurface(found);
                }
            }

            builder.Register<AddressablesUIAssetProvider>(Lifetime.Singleton).As<IUIAssetProvider>();
            builder.Register<AddressablesDataProvider>(Lifetime.Singleton).As<IDataProvider>();

            builder.Register<BenchmarkTelemetryService>(Lifetime.Singleton)
                .AsImplementedInterfaces()
                .AsSelf();

            builder.Register<BenchmarkRunnerService>(Lifetime.Singleton)
                .AsImplementedInterfaces()
                .AsSelf();

            base.Configure(builder);
        }

        protected override void ConfigureWindows(IContainerBuilder builder)
        {
            builder.Register<ShowcaseTextFormatter>(Lifetime.Singleton).As<IShowcaseTextFormatter>().As<IShowcasePreloadable>();
            builder.Register<ShowcaseThemeService>(Lifetime.Singleton);
            builder.Register<LifecycleMonitorService>(Lifetime.Singleton).As<ILifecycleMonitorService>();
            builder.Register<CounterService>(Lifetime.Singleton).As<ICounterService>();
            builder.Register<ModalStateService>(Lifetime.Singleton).As<IModalStateService>();
            builder.Register<InventoryService>(Lifetime.Singleton).As<IInventoryService>();
            builder.Register<RecycledListService>(Lifetime.Singleton).As<IRecycledListService>();
            builder.Register<ShowcaseDataLoader>(Lifetime.Singleton).As<IShowcaseDataLoader>();
            builder.Register<CraneManipulatorService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<RetroCraneStageService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<AddressablesAdditiveSceneLoader>(Lifetime.Singleton)
                .WithParameter(typeof(LifetimeScope), this)
                .As<IAdditiveSceneLoader>();
            builder.Register<HubNavigationService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<TahoeDesktopService>(Lifetime.Singleton).As<ITahoeDesktopService>();

            builder.Register<WelcomeHubViewModel>(Lifetime.Transient);
            builder.Register<MacOSTahoeViewModel>(Lifetime.Transient);
            builder.Register<ManipulatorViewModel>(Lifetime.Transient);
            builder.Register<RetroCraneHudViewModel>(Lifetime.Transient);
            builder.Register<SimulationsListViewModel>(Lifetime.Transient);
            builder.Register<ShowcaseFrameViewModel>(Lifetime.Singleton);
            builder.Register<LoadingSpinnerViewModel>(Lifetime.Transient);
            builder.Register<LifecycleWindowViewModel>(Lifetime.Transient);
            builder.Register<ReactiveCounterViewModel>(Lifetime.Transient);
            builder.Register<RecycledListWindowViewModel>(Lifetime.Transient);
            builder.Register<ModalDialogViewModel>(Lifetime.Transient);
            builder.Register<InventoryWindowViewModel>(Lifetime.Transient);
            builder.Register<ThemeMatrixWindowViewModel>(Lifetime.Transient);

            builder.Register<AppEntryPoint>(Lifetime.Singleton)
                .AsImplementedInterfaces()
                .AsSelf();
        }
    }
}
