using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using SUIF.API;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Data;
using SUIF.Showcase.Editor;
using SUIF.Showcase.Hub;
using SUIF.Showcase.RetroCrane;
using SUIF.Showcase.Services;
using SUIF.Showcase.Windows.Counter;
using SUIF.Showcase.Windows.Lifecycle;
using SUIF.ViewSystems;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Tests
{
    [TestFixture]
    public sealed class RetroCraneTests
    {
        private InMemoryTestDataProvider _dataProvider;
        private CraneManipulatorService _craneService;

        [SetUp]
        public void SetUp()
        {
            _dataProvider = InMemoryTestDataProvider.CreateFromProjectAssets();
            _craneService = new CraneManipulatorService(_dataProvider);
            _craneService.AcquireAsync().GetAwaiter().GetResult();
        }

        [TearDown]
        public void TearDown()
        {
            _craneService.Dispose();
            _dataProvider.Dispose();
        }

        [Test]
        public void AddressablesCatalogs_AllIncludingRetroCraneAreValid()
        {
            Assert.DoesNotThrow(ShowcaseAddressablesDataTool.ValidateAll);
            Assert.That(_craneService.IsLoaded, Is.True);
            Assert.That(_craneService.Catalog.SceneTitle, Is.EqualTo("RetroCrane3D"));
        }

        [Test]
        public void SetDirectionHeld_UpdatesAxisPromptAndResetRestoresOrigin()
        {
            _craneService.SetDirectionHeld(CraneMoveAxis.Up, true);

            Assert.That(_craneService.State.CurrentValue.ActiveAxis, Is.EqualTo(CraneMoveAxis.Up));
            Assert.That(_craneService.State.CurrentValue.IsMoving, Is.True);
            Assert.That(_craneService.State.CurrentValue.AxisBadge, Does.Contain("ELEVATE"));

            _craneService.SetDirectionHeld(CraneMoveAxis.Up, false);
            Assert.That(_craneService.State.CurrentValue.IsMoving, Is.False);

            _craneService.Reset();
            Assert.That(_craneService.State.CurrentValue.NormalizedX, Is.EqualTo(0f));
            Assert.That(_craneService.State.CurrentValue.NormalizedY, Is.EqualTo(0f));
            Assert.That(_craneService.State.CurrentValue.ResetCount, Is.EqualTo(1));
            Assert.That(_craneService.State.CurrentValue.AxisBadge, Does.Contain("RECALIBRATED"));
        }

        [Test]
        public void HubNavigation_OpenAndReturnFromRetroCrane3D_LoadsAndUnloadsAdditiveScene()
        {
            var flow = new StubFlow();
            var sceneLoader = new StubAdditiveSceneLoader();
            using var hub = new HubNavigationService(
                flow,
                craneService: _craneService,
                sceneLoader: sceneLoader);

            hub.OpenHubAsync().GetAwaiter().GetResult();
            hub.OpenStyleAsync(HubStyleType.RetroCrane3D).GetAwaiter().GetResult();

            Assert.That(hub.ActiveScreen.CurrentValue, Is.EqualTo(HubScreenId.RetroCrane3D));
            Assert.That(sceneLoader.LoadedKey, Is.EqualTo(ShowcaseDataKeys.RetroCraneScene));
            Assert.That(sceneLoader.IsSceneLoaded, Is.True);
            Assert.That(flow.LastOpened, Is.EqualTo(typeof(RetroCraneHudView)));

            hub.ReturnToHubAsync().GetAwaiter().GetResult();

            Assert.That(hub.ActiveScreen.CurrentValue, Is.EqualTo(HubScreenId.Hub));
            Assert.That(sceneLoader.IsSceneLoaded, Is.False);
            Assert.That(flow.LastClosed, Is.EqualTo(typeof(RetroCraneHudView)));
        }

        [Test]
        public void StageService_TogglesSimulationsList_AndCyclesStageViews()
        {
            var flow = new StubFlow();
            var stageGo = new GameObject("TestStageSurface");
            stageGo.AddComponent<UIDocument>();
            var stageSurface = stageGo.AddComponent<WorldSpaceUISurface>();

            try
            {
                using var stageService = new RetroCraneStageService(flow, _craneService);
                stageService.RegisterStageSurface(stageSurface);

                Assert.That(stageGo.activeSelf, Is.False);
                Assert.That(stageService.IsSimulationsListOpen, Is.False);

                stageService.ToggleSimulationsListAsync().GetAwaiter().GetResult();
                Assert.That(stageService.IsSimulationsListOpen, Is.True);
                Assert.That(flow.LastOpened, Is.EqualTo(typeof(SimulationsListView)));

                stageService.ToggleSimulationsListAsync().GetAwaiter().GetResult();
                Assert.That(stageService.IsSimulationsListOpen, Is.False);
                Assert.That(flow.LastClosed, Is.EqualTo(typeof(SimulationsListView)));

                stageService.CycleStageViewAsync().GetAwaiter().GetResult();
                Assert.That(stageService.CurrentStageView, Is.EqualTo(RetroCraneStageViewKind.Lifecycle));
                Assert.That(stageGo.activeSelf, Is.True);
                Assert.That(flow.LastOpened, Is.EqualTo(typeof(LifecycleWindowView)));

                stageService.CycleStageViewAsync().GetAwaiter().GetResult();
                Assert.That(stageService.CurrentStageView, Is.EqualTo(RetroCraneStageViewKind.Counter));
                Assert.That(flow.LastOpened, Is.EqualTo(typeof(ReactiveCounterView)));

                stageService.CloseStageView();
                Assert.That(stageService.CurrentStageView, Is.EqualTo(RetroCraneStageViewKind.None));
                Assert.That(stageGo.activeSelf, Is.False);

                stageService.CycleStageViewAsync().GetAwaiter().GetResult();
                Assert.That(stageService.CurrentStageView, Is.EqualTo(RetroCraneStageViewKind.Lifecycle));
                Assert.That(stageGo.activeSelf, Is.True);

                stageService.CloseAllAsync().GetAwaiter().GetResult();
                Assert.That(stageService.CurrentStageView, Is.EqualTo(RetroCraneStageViewKind.None));
                Assert.That(stageGo.activeSelf, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(stageGo);
            }
        }

        private sealed class StubAdditiveSceneLoader : IAdditiveSceneLoader
        {
            public bool IsSceneLoaded { get; private set; }
            public string LoadedKey { get; private set; }

            public UniTask LoadAdditiveSceneAsync(string sceneKey, CancellationToken ct = default)
            {
                LoadedKey = sceneKey;
                IsSceneLoaded = true;
                return UniTask.CompletedTask;
            }

            public UniTask UnloadAdditiveSceneAsync(CancellationToken ct = default)
            {
                IsSceneLoaded = false;
                return UniTask.CompletedTask;
            }

            public void Dispose()
            {
                IsSceneLoaded = false;
            }
        }

        private sealed class StubFlow : IUIFlow
        {
            public System.Type LastOpened { get; private set; }
            public System.Type LastClosed { get; private set; }

            public UniTask<TView> OpenAsync<TView>(CancellationToken ct = default) where TView : class, IView
            {
                LastOpened = typeof(TView);
                return UniTask.FromResult<TView>(null);
            }

            public UniTask<TView> OpenAsync<TView>(IUISurface surface, CancellationToken ct = default) where TView : class, IView => OpenAsync<TView>(ct);
            public UniTask<TView> OpenAsync<TView>(string surfaceId, CancellationToken ct = default) where TView : class, IView => OpenAsync<TView>(ct);
            public UniTask<TView> OpenViewAsync<TView>(CancellationToken ct = default) where TView : class, IView => OpenAsync<TView>(ct);

            public void Close<TView>() where TView : class, IView
            {
                LastClosed = typeof(TView);
            }

            public void Close<TView>(IUISurface surface) where TView : class, IView => Close<TView>();
            public void Close<TView>(string surfaceId) where TView : class, IView => Close<TView>();
            public UniTask CloseViewAsync<TView>(CancellationToken ct = default) where TView : class, IView => UniTask.CompletedTask;
            public void CloseSurface(IUISurface surface, bool destroy = false) { }
            public void CloseSurface(string surfaceId, bool destroy = false) { }
            public void CloseAll() { }
        }
    }
}
