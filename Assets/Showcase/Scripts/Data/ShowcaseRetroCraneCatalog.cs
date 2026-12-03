using System;
using System.Collections.Generic;
using SUIF.API;
using SUIF.Common;
using SUIF.Showcase.Contracts;
using UnityEngine;

namespace SUIF.Showcase.Data
{
    [CreateAssetMenu(menuName = "SUIF Showcase/Retro Crane Catalog", fileName = "ShowcaseRetroCraneCatalog")]
    public sealed class ShowcaseRetroCraneCatalog : ScriptableObject, IDtoSource<RetroCraneCatalogDto>
    {
        [Serializable]
        public struct AxisPromptEntry
        {
            public string AxisBadge;
            [TextArea] public string Instruction;
        }

        [SerializeField, TextArea] private string _defaultInstruction =
            "There should be a description\nhere\nor\nan instruction";
        [SerializeField] private string _readyBadge = "SYS // READY";
        [SerializeField] private string _recalibratedBadge = "SYS // RECALIBRATED";
        [SerializeField] private string _backButtonLabel = "<- BACK TO HUB";
        [SerializeField] private string _sceneBadgeLabel = "3D SPATIAL LAB // SUIF MULTI-SURFACE";
        [SerializeField] private string _sceneTitle = "RetroCrane3D";
        [SerializeField] private string _sceneHint = "HOLD D-PAD OR WASD / ARROWS  |  R / SPACE TO RESET";
        [SerializeField] private string _simulationsListTitle = "SIMULATIONS // LIST VIEW";
        [SerializeField] private string _simulationsListEmptyLabel = "0 SIMULATIONS LOADED // EMPTY LIST VIEW";
        [SerializeField] private string _simulationsListBadge = "SIM // LIST VIEW";
        [SerializeField, TextArea] private string _simulationsListInstruction =
            "SIMULATIONS LIST TOGGLED\nListView overlay ready for simulation presets.";
        [SerializeField] private string _stage3DOpenBadge = "STAGE 3D // ACTIVE";
        [SerializeField] private string _stage3DClosedBadge = "STAGE 3D // STANDBY";
        [SerializeField, TextArea] private string _stage3DClosedInstruction =
            "3D STAGE CLEARED\nClick the 3D stage button to cycle project views.";
        [SerializeField] private Dictionary<CraneMoveAxis, AxisPromptEntry> _axisPrompts = new();

        public RetroCraneCatalogDto CreateDto()
        {
            var keys = new List<CraneMoveAxis>(_axisPrompts.Count);
            var dtos = new List<CraneAxisPromptDto>(_axisPrompts.Count);

            foreach (var pair in _axisPrompts)
            {
                keys.Add(pair.Key);
                dtos.Add(new CraneAxisPromptDto(pair.Value.AxisBadge, pair.Value.Instruction));
            }

            var cache = new ReadOnlyCatalogCache<CraneMoveAxis, CraneAxisPromptDto>(
                keys.ToArray(),
                dtos.ToArray());

            return new RetroCraneCatalogDto(
                _defaultInstruction,
                _readyBadge,
                _recalibratedBadge,
                _backButtonLabel,
                _sceneBadgeLabel,
                _sceneTitle,
                _sceneHint,
                _simulationsListTitle,
                _simulationsListEmptyLabel,
                _simulationsListBadge,
                _simulationsListInstruction,
                _stage3DOpenBadge,
                _stage3DClosedBadge,
                _stage3DClosedInstruction,
                cache);
        }
    }
}
