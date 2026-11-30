using System;
using System.Collections.Generic;
using SUIF.API;
using SUIF.Common;
using SUIF.Showcase.Contracts;
using UnityEngine;

namespace SUIF.Showcase.Data
{
    [Serializable]
    public struct LifecycleBootEntry
    {
        public int Hour;
        public int Minute;
        public int Second;
        public int Centisecond;
        public LifecycleStageId Stage;
        public string Message;

        public LifecycleLogEntryDto ToDto()
        {
            return new LifecycleLogEntryDto(Hour, Minute, Second, Centisecond, Stage, Message, true);
        }
    }

    [CreateAssetMenu(menuName = "SUIF Showcase/Lifecycle Catalog", fileName = "ShowcaseLifecycleCatalog")]
    public sealed class ShowcaseLifecycleCatalog : ScriptableObject, IDtoSource<LifecycleCatalogDto>
    {
        [SerializeField] private int _maxLogs = 10;
        [SerializeField] private LifecycleBootEntry[] _initialLogs;
        [SerializeField] private Dictionary<LifecycleStageId, string> _transitionMessages = new();

        public LifecycleCatalogDto CreateDto()
        {
            LifecycleLogEntryDto[] bootLogs;
            if (_initialLogs == null || _initialLogs.Length == 0)
            {
                bootLogs = Array.Empty<LifecycleLogEntryDto>();
            }
            else
            {
                bootLogs = new LifecycleLogEntryDto[_initialLogs.Length];
                for (int i = 0; i < _initialLogs.Length; i++)
                {
                    bootLogs[i] = _initialLogs[i].ToDto();
                }
            }

            var messages = new ReadOnlyCatalogCache<LifecycleStageId, string>(_transitionMessages);
            return new LifecycleCatalogDto(_maxLogs, bootLogs, messages);
        }
    }
}
