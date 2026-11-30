using SUIF.API;
using SUIF.Showcase.Contracts;
using UnityEngine;

namespace SUIF.Showcase.Data
{
    [CreateAssetMenu(menuName = "SUIF Showcase/Recycled List Catalog", fileName = "ShowcaseRecycledListCatalog")]
    public sealed class ShowcaseRecycledListCatalog : ScriptableObject, IDtoSource<RecycledListCatalogDto>
    {
        [SerializeField] private int _defaultNodeCount = 18;
        [SerializeField] private int _slotsPerPage = 6;
        [SerializeField] private uint _baseAddress = 0x00F410u;
        [SerializeField] private float _baseLatencyMs = 0.12f;
        [SerializeField] private float _latencyStepMs = 0.03f;
        [SerializeField] private string _hotSwapLabel = "HOT_SWAP";
        [SerializeField] private string _recycledLabel = "RECYCLED";
        [SerializeField] private string _nodePoolPrefix = "NODE_";
        [SerializeField] private string _addressPrefix = "MEM: 0x";

        public RecycledListCatalogDto CreateDto()
        {
            return new RecycledListCatalogDto(
                _defaultNodeCount,
                _slotsPerPage,
                _baseAddress,
                _baseLatencyMs,
                _latencyStepMs,
                _hotSwapLabel,
                _recycledLabel,
                _nodePoolPrefix,
                _addressPrefix);
        }
    }
}
