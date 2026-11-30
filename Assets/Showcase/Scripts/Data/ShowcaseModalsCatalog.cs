using System;
using System.Collections.Generic;
using SUIF.API;
using SUIF.Common;
using SUIF.Showcase.Contracts;
using UnityEngine;

namespace SUIF.Showcase.Data
{
    [Serializable]
    public struct ModalPresetEntry
    {
        public string Title;
        [TextArea(2, 5)] public string Body;

        public ModalPresetDto ToDto(string id)
        {
            return new ModalPresetDto(id, Title, Body);
        }
    }

    [CreateAssetMenu(menuName = "SUIF Showcase/Modals Catalog", fileName = "ShowcaseModalsCatalog")]
    public sealed class ShowcaseModalsCatalog : ScriptableObject, IDtoSource<ModalsCatalogDto>
    {
        [SerializeField] private string _depthPrefix = "DEPTH: ";
        [SerializeField] private Dictionary<string, ModalPresetEntry> _presets = new();

        public ModalsCatalogDto CreateDto()
        {
            var cache = ReadOnlyCatalogCache<string, ModalPresetDto>.FromDictionary(
                _presets,
                static (key, entry) => entry.ToDto(key),
                StringComparer.Ordinal);

            return new ModalsCatalogDto(_depthPrefix, cache);
        }
    }
}
