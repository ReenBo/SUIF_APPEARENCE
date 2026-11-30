using System;
using SUIF.API;
using SUIF.Showcase.Contracts;
using UnityEngine;

namespace SUIF.Showcase.Data
{
    [CreateAssetMenu(menuName = "SUIF Showcase/Counter Catalog", fileName = "ShowcaseCounterCatalog")]
    public sealed class ShowcaseCounterCatalog : ScriptableObject, IDtoSource<CounterCatalogDto>
    {
        [SerializeField] private int _initialValue;
        [SerializeField] private int _maxHistory = 7;
        [SerializeField] private int[] _initialHistory;
        [SerializeField] private string _valueFormat = "{0:D3}";

        public CounterCatalogDto CreateDto()
        {
            var history = _initialHistory != null ? (int[])_initialHistory.Clone() : Array.Empty<int>();
            return new CounterCatalogDto(_initialValue, _maxHistory, history, _valueFormat);
        }
    }
}
