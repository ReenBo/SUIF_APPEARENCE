using System;
using System.Collections.Generic;
using SUIF.API;
using SUIF.Common;
using SUIF.Showcase.Contracts;
using UnityEngine;

namespace SUIF.Showcase.Data
{
    [Serializable]
    public struct TahoeThemeEntry
    {
        public string CssClass;

        public TahoeThemeDto ToDto(TahoeThemeId id)
        {
            return new TahoeThemeDto(id, CssClass);
        }
    }

    [Serializable]
    public struct TahoeWindowEntry
    {
        public string HeaderTitle;
        public Vector2 InitialOffset;
        public Color IconColor;

        public TahoeWindowDto ToDto(TahoeWindowId id)
        {
            return new TahoeWindowDto(id, HeaderTitle, InitialOffset, IconColor);
        }
    }

    [Serializable]
    public struct TahoeCopyEntry
    {
        public string IdleStageHeader;
        public string OpenStagePrefix;
        public string BenchmarkRunningText;
        public string BenchmarkCompleteText;
        public Color EmptyIconColor;
        public int RecycledRowCount;
        public int Inv6SlotCount;
        public int Inv100SlotCount;
        public string Inv100TitlePrefix;
        public string Inv100SlotPrefix;
        public string Inv100QtyPrefix;
        public string[] Inv100Rarities;
        public string ListRowTitlePrefix;
        public string ListRowSlotPrefix;

        public TahoeCopyDto ToDto()
        {
            return new TahoeCopyDto(
                IdleStageHeader,
                OpenStagePrefix,
                BenchmarkRunningText,
                BenchmarkCompleteText,
                EmptyIconColor,
                RecycledRowCount,
                Inv6SlotCount,
                Inv100SlotCount,
                Inv100TitlePrefix,
                Inv100SlotPrefix,
                Inv100QtyPrefix,
                Inv100Rarities != null ? (string[])Inv100Rarities.Clone() : Array.Empty<string>(),
                ListRowTitlePrefix,
                ListRowSlotPrefix);
        }
    }

    [CreateAssetMenu(menuName = "SUIF Showcase/Tahoe Catalog", fileName = "ShowcaseTahoeCatalog")]
    public sealed class ShowcaseTahoeCatalog : ScriptableObject, IDtoSource<TahoeCatalogDto>
    {
        [SerializeField] private Dictionary<TahoeThemeId, TahoeThemeEntry> _themes = new();
        [SerializeField] private Dictionary<TahoeWindowId, TahoeWindowEntry> _windows = new();
        [SerializeField] private Dictionary<LifecycleStageId, string> _lifecycleLabels = new();
        [SerializeField] private TahoeCopyEntry _copy;

        public TahoeCatalogDto CreateDto()
        {
            var themesCache = ReadOnlyCatalogCache<TahoeThemeId, TahoeThemeDto>.FromDictionary(
                _themes,
                static (id, entry) => entry.ToDto(id));

            var windowsCache = ReadOnlyCatalogCache<TahoeWindowId, TahoeWindowDto>.FromDictionary(
                _windows,
                static (id, entry) => entry.ToDto(id));

            var lifecycleCache = new ReadOnlyCatalogCache<LifecycleStageId, string>(_lifecycleLabels);

            return new TahoeCatalogDto(themesCache, windowsCache, lifecycleCache, _copy.ToDto());
        }
    }
}
