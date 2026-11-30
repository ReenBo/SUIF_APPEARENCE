using System;
using System.Collections.Generic;
using SUIF.API;
using SUIF.Common;
using SUIF.Showcase.Contracts;
using UnityEngine;

namespace SUIF.Showcase.Data
{
    [Serializable]
    public struct FrameModuleMetaEntry
    {
        public int NavNumber;
        public string Title;
        public string BaseReadout;
        public string ViewportSubBadge;
        public string FooterWindowName;

        public FrameModuleMetaDto ToDto(ShowcaseModuleId id)
        {
            return new FrameModuleMetaDto(id, NavNumber, Title, BaseReadout, ViewportSubBadge, FooterWindowName);
        }
    }

    [Serializable]
    public struct FrameThemeEntry
    {
        public string CssClass;
        public string DisplayName;

        public FrameThemeDto ToDto(ShowcaseThemeId id)
        {
            return new FrameThemeDto(id, CssClass, DisplayName);
        }
    }

    [Serializable]
    public struct FrameCopyEntry
    {
        public string OpenStateText;
        public string ClosedStateText;
        public string CloseModalHint;
        public string CloseWindowHint;
        public string ModalMountedTelemetry;
        public string ModalStandbyTelemetry;
        public string LayerTagPrefix;
        public string LayerBaseModalSuffix;
        public string LayerBaseSuffix;
        public string ViewportIdPrefix;
        public string StandbyCoordsText;
        public string ActiveCoordsText;
        public string OverlayCoordsBasePrefix;
        public string OverlayCoordsSuffix;
        public string FooterOpenedPrefix;
        public string FooterClosedText;
        public string FooterModalMountedText;
        public string FooterModalUnmountedText;
        public string FooterBenchmarkRunningText;
        public string FooterBenchmarkDoneText;
        public string FooterReadyText;
        public string BenchmarkActiveText;
        public string BenchmarkIdleText;
        public string[] SpinnerGlyphs;
        public string LoadingPreloadingPrefix;
        public string LoadingCompletedPrefix;
        public string LoadingStandbyPrefix;

        public FrameCopyDto ToDto()
        {
            return new FrameCopyDto(
                OpenStateText,
                ClosedStateText,
                CloseModalHint,
                CloseWindowHint,
                ModalMountedTelemetry,
                ModalStandbyTelemetry,
                LayerTagPrefix,
                LayerBaseModalSuffix,
                LayerBaseSuffix,
                ViewportIdPrefix,
                StandbyCoordsText,
                ActiveCoordsText,
                OverlayCoordsBasePrefix,
                OverlayCoordsSuffix,
                FooterOpenedPrefix,
                FooterClosedText,
                FooterModalMountedText,
                FooterModalUnmountedText,
                FooterBenchmarkRunningText,
                FooterBenchmarkDoneText,
                FooterReadyText,
                BenchmarkActiveText,
                BenchmarkIdleText,
                SpinnerGlyphs != null ? (string[])SpinnerGlyphs.Clone() : Array.Empty<string>(),
                LoadingPreloadingPrefix,
                LoadingCompletedPrefix,
                LoadingStandbyPrefix);
        }
    }

    [CreateAssetMenu(menuName = "SUIF Showcase/Frame Catalog", fileName = "ShowcaseFrameCatalog")]
    public sealed class ShowcaseFrameCatalog : ScriptableObject, IDtoSource<FrameCatalogDto>
    {
        [SerializeField] private Dictionary<ShowcaseModuleId, FrameModuleMetaEntry> _modules = new();
        [SerializeField] private Dictionary<ShowcaseThemeId, FrameThemeEntry> _themes = new();
        [SerializeField] private FrameCopyEntry _copy;

        public FrameCatalogDto CreateDto()
        {
            var modulesCache = ReadOnlyCatalogCache<ShowcaseModuleId, FrameModuleMetaDto>.FromDictionary(
                _modules,
                static (id, entry) => entry.ToDto(id));

            var themesCache = ReadOnlyCatalogCache<ShowcaseThemeId, FrameThemeDto>.FromDictionary(
                _themes,
                static (id, entry) => entry.ToDto(id));

            return new FrameCatalogDto(modulesCache, themesCache, _copy.ToDto());
        }
    }
}
