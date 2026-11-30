using System.Collections.Generic;
using SUIF.API;
using SUIF.Common;
using SUIF.Showcase.Contracts;
using UnityEngine;

namespace SUIF.Showcase.Data
{
    [CreateAssetMenu(menuName = "SUIF Showcase/Hub Catalog", fileName = "ShowcaseHubCatalog")]
    public sealed class ShowcaseHubCatalog : ScriptableObject, IDtoSource<HubCatalogDto>
    {
        [SerializeField] private Dictionary<FutureSlotId, string> _futureSlotMessages = new();

        public HubCatalogDto CreateDto()
        {
            var cache = new ReadOnlyCatalogCache<FutureSlotId, string>(_futureSlotMessages);
            return new HubCatalogDto(cache);
        }
    }
}
