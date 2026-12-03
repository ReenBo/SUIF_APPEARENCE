using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using SUIF.API;
using SUIF.Attributes;
using SUIF.Base;
using SUIF.Common;
using SUIF.ViewSystems;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Tests
{
    [TestFixture]
    public sealed class SUIFMultiSurfaceTests
    {
        private UISurfaceRegistry _registry;
        private ViewCache _viewCache;
        private StubAssetProvider _assetProvider;
        private StubResolver _resolver;
        private UIWindowManager _windowManager;
        private ViewFactory _viewFactory;
        private UIThemeService _themeService;
        private UIFlow _uiFlow;
        private StubSurface _overlaySurface;
        private StubSurface _worldSurface;
        private StubSurface _curvedSurface;

        [SetUp]
        public void SetUp()
        {
            _registry = new UISurfaceRegistry();
            _viewCache = new ViewCache();
            _assetProvider = new StubAssetProvider();
            _resolver = new StubResolver();
            _windowManager = new UIWindowManager(_registry);
            _viewFactory = new ViewFactory(_resolver, _registry, _assetProvider);
            _themeService = new UIThemeService(_registry, _assetProvider);
            _uiFlow = new UIFlow(_viewFactory, _viewCache, _windowManager, _registry);

            _overlaySurface = new StubSurface("overlay", UISurfaceKind.Overlay2D, true, withLayers: true);
            _worldSurface = new StubSurface("counter-3d", UISurfaceKind.WorldSpace3D, true, withLayers: false);
            _curvedSurface = new StubSurface("curved-list", UISurfaceKind.RenderTexture3D, false, withLayers: false);

            _registry.RegisterSurface(_overlaySurface, true);
            _registry.RegisterSurface(_worldSurface);
            _registry.RegisterSurface(_curvedSurface);
        }

        [TearDown]
        public void TearDown()
        {
            _uiFlow.Dispose();
            _themeService.Dispose();
            _assetProvider.Dispose();
        }

        [Test]
        public void SameViewType_OpensIndependently_OnOverlayAnd3DSurfaces()
        {
            var overlayView = _uiFlow.OpenAsync<TestSampleView>().GetAwaiter().GetResult();
            var worldView = _uiFlow.OpenAsync<TestSampleView>(_worldSurface).GetAwaiter().GetResult();
            var curvedView = _uiFlow.OpenAsync<TestSampleView>("curved-list").GetAwaiter().GetResult();

            Assert.That(overlayView, Is.Not.Null);
            Assert.That(worldView, Is.Not.Null);
            Assert.That(curvedView, Is.Not.Null);
            Assert.That(overlayView, Is.Not.SameAs(worldView));
            Assert.That(worldView, Is.Not.SameAs(curvedView));

            Assert.That(_overlaySurface.WindowsLayer.childCount, Is.EqualTo(1));
            Assert.That(_worldSurface.RootContainer.childCount, Is.EqualTo(1));
            Assert.That(_curvedSurface.RootContainer.childCount, Is.EqualTo(1));
        }

        [Test]
        public void Unregistering3DSurface_DestroysOnlyThatSurfaceViews_KeepsOverlayIntact()
        {
            var overlayView = _uiFlow.OpenAsync<TestSampleView>().GetAwaiter().GetResult();
            var worldView = _uiFlow.OpenAsync<TestSampleView>(_worldSurface).GetAwaiter().GetResult();

            _registry.UnregisterSurface(_worldSurface);

            Assert.That(worldView.IsDisposed, Is.True);
            Assert.That(overlayView.IsDisposed, Is.False);
            Assert.That(_viewCache.TryGetView(typeof(TestSampleView), "counter-3d", out _), Is.False);
            Assert.That(_viewCache.TryGetView(typeof(TestSampleView), "overlay", out _), Is.True);
            Assert.That(_worldSurface.RootContainer.childCount, Is.EqualTo(0));
            Assert.That(_overlaySurface.WindowsLayer.childCount, Is.EqualTo(1));
        }

        [Test]
        public void ThemeService_SkinsInheritedSurfaces_AndSkipsOptOutSurfaces()
        {
            _themeService.SetTypographyThemeAsync("test-theme").GetAwaiter().GetResult();

            Assert.That(_overlaySurface.RootContainer.styleSheets.count, Is.EqualTo(1));
            Assert.That(_worldSurface.RootContainer.styleSheets.count, Is.EqualTo(1));
            Assert.That(_curvedSurface.RootContainer.styleSheets.count, Is.EqualTo(0));

            var lateSurface = new StubSurface("late-3d", UISurfaceKind.WorldSpace3D, true, false);
            _registry.RegisterSurface(lateSurface);

            Assert.That(lateSurface.RootContainer.styleSheets.count, Is.EqualTo(1));
        }

        [Test]
        public void ClosingSingleSurfaceView_DoesNotAffectSameViewOnOtherSurface()
        {
            var overlayView = _uiFlow.OpenAsync<TestSampleView>().GetAwaiter().GetResult();
            var worldView = _uiFlow.OpenAsync<TestSampleView>(_worldSurface).GetAwaiter().GetResult();

            _uiFlow.Close<TestSampleView>(_worldSurface);

            Assert.That(worldView.VisualElement.style.display.value, Is.EqualTo(DisplayStyle.None));
            Assert.That(overlayView.VisualElement.style.display.value, Is.Not.EqualTo(DisplayStyle.None));
        }

        [UIView("TestSampleView", UILayer.Windows, UILoadingMode.Cached)]
        private sealed class TestSampleView : BaseView<TestSampleViewModel>
        {
            public bool IsDisposed { get; private set; }

            public TestSampleView(VisualElement root) : base(root)
            {
            }

            protected override void Bind()
            {
            }

            public override void Dispose()
            {
                IsDisposed = true;
                base.Dispose();
            }
        }

        private sealed class TestSampleViewModel : BaseViewModel
        {
        }

        private sealed class StubSurface : IUISurface
        {
            public string SurfaceId { get; }
            public UISurfaceKind Kind { get; }
            public bool InheritGlobalTheme { get; }
            public VisualElement RootContainer { get; }
            public VisualElement WindowsLayer { get; }

            public StubSurface(string surfaceId, UISurfaceKind kind, bool inheritGlobalTheme, bool withLayers)
            {
                SurfaceId = surfaceId;
                Kind = kind;
                InheritGlobalTheme = inheritGlobalTheme;
                RootContainer = new VisualElement { name = $"{surfaceId}-root" };

                if (withLayers)
                {
                    WindowsLayer = new VisualElement { name = UILayer.Windows.ToContainerName() };
                    RootContainer.Add(WindowsLayer);
                }
            }

            public VisualElement ResolveMountContainer(UILayer layer)
            {
                if (WindowsLayer != null && layer == UILayer.Windows)
                {
                    return WindowsLayer;
                }

                return RootContainer;
            }

            public void MountView(VisualElement viewElement, UILayer layer)
            {
                ResolveMountContainer(layer).Add(viewElement);
            }
        }

        private sealed class StubResolver : IUIDependencyResolver
        {
            public T Resolve<T>() => (T)Resolve(typeof(T));

            public object Resolve(Type type) => Activator.CreateInstance(type);

            public bool TryResolve<T>(out T resolved)
            {
                resolved = Resolve<T>();
                return resolved != null;
            }
        }

        private sealed class StubAssetProvider : IUIAssetProvider, IDisposable
        {
            private readonly VisualTreeAsset _vta = ScriptableObject.CreateInstance<VisualTreeAsset>();
            private readonly StyleSheet _sheet = ScriptableObject.CreateInstance<StyleSheet>();

            public UniTask<T> LoadAssetAsync<T>(string key, CancellationToken ct = default) where T : UnityEngine.Object
            {
                if (typeof(T) == typeof(VisualTreeAsset))
                {
                    return UniTask.FromResult((T)(object)_vta);
                }

                if (typeof(T) == typeof(StyleSheet))
                {
                    return UniTask.FromResult((T)(object)_sheet);
                }

                return UniTask.FromResult<T>(null);
            }

            public void ReleaseAsset(string key)
            {
            }

            public void Dispose()
            {
                UnityEngine.Object.DestroyImmediate(_vta);
                UnityEngine.Object.DestroyImmediate(_sheet);
            }
        }
    }
}
