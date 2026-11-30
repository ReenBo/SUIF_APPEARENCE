using System;
using System.Collections.Generic;
using SUIF.API;
using SUIF.Common;
using SUIF.Showcase.Contracts;
using UnityEngine;

namespace SUIF.Showcase.Data
{
    [Serializable]
    public struct InventoryItemEntry
    {
        public string DisplayCode;
        public string Name;
        public string Category;
        [TextArea(2, 4)] public string Description;
        public float WeightKg;
        public string RarityBadge;
        public string StatPrefix;
        public string StatSuffix;
        public int StatValue;
        public Sprite Icon;
        public Color EffectTint;

        public InventoryItemDto ToDto(string id)
        {
            return new InventoryItemDto(
                id,
                DisplayCode,
                Name,
                Category,
                Description,
                WeightKg,
                RarityBadge,
                StatPrefix,
                StatSuffix,
                StatValue,
                Icon,
                EffectTint);
        }
    }

    [CreateAssetMenu(menuName = "SUIF Showcase/Inventory Catalog", fileName = "ShowcaseInventoryCatalog")]
    public sealed class ShowcaseInventoryCatalog : ScriptableObject, IDtoSource<InventoryCatalogDto>
    {
        [SerializeField] private Material _sharedIconMaterial;
        [SerializeField] private Dictionary<string, InventoryItemEntry> _entries = new();

        public InventoryCatalogDto CreateDto()
        {
            var cache = ReadOnlyCatalogCache<string, InventoryItemDto>.FromDictionary(
                _entries,
                static (key, entry) => entry.ToDto(key),
                StringComparer.Ordinal);

            float totalWeight = 0f;
            var span = cache.AsSpan();
            for (int i = 0; i < span.Length; i++)
            {
                totalWeight += span[i].WeightKg;
            }

            return new InventoryCatalogDto(cache, _sharedIconMaterial, totalWeight);
        }
    }
}
