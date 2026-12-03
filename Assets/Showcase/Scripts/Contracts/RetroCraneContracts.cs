using SUIF.Common;

namespace SUIF.Showcase.Contracts
{
    public enum CraneMoveAxis : byte
    {
        None = 0,
        Up = 1,
        Down = 2,
        Left = 3,
        Right = 4
    }

    public readonly struct CraneAxisPromptDto
    {
        public readonly string AxisBadge;
        public readonly string Instruction;

        public CraneAxisPromptDto(string axisBadge, string instruction)
        {
            AxisBadge = axisBadge;
            Instruction = instruction;
        }
    }

    public readonly struct RetroCraneCatalogDto
    {
        public readonly string DefaultInstruction;
        public readonly string ReadyBadge;
        public readonly string RecalibratedBadge;
        public readonly string BackButtonLabel;
        public readonly string SceneBadgeLabel;
        public readonly string SceneTitle;
        public readonly string SceneHint;
        public readonly string SimulationsListTitle;
        public readonly string SimulationsListEmptyLabel;
        public readonly string SimulationsListBadge;
        public readonly string SimulationsListInstruction;
        public readonly string Stage3DOpenBadge;
        public readonly string Stage3DClosedBadge;
        public readonly string Stage3DClosedInstruction;
        public readonly ReadOnlyCatalogCache<CraneMoveAxis, CraneAxisPromptDto> AxisPrompts;

        public RetroCraneCatalogDto(
            string defaultInstruction,
            string readyBadge,
            string recalibratedBadge,
            string backButtonLabel,
            string sceneBadgeLabel,
            string sceneTitle,
            string sceneHint,
            string simulationsListTitle,
            string simulationsListEmptyLabel,
            string simulationsListBadge,
            string simulationsListInstruction,
            string stage3DOpenBadge,
            string stage3DClosedBadge,
            string stage3DClosedInstruction,
            ReadOnlyCatalogCache<CraneMoveAxis, CraneAxisPromptDto> axisPrompts)
        {
            DefaultInstruction = defaultInstruction;
            ReadyBadge = readyBadge;
            RecalibratedBadge = recalibratedBadge;
            BackButtonLabel = backButtonLabel;
            SceneBadgeLabel = sceneBadgeLabel;
            SceneTitle = sceneTitle;
            SceneHint = sceneHint;
            SimulationsListTitle = simulationsListTitle;
            SimulationsListEmptyLabel = simulationsListEmptyLabel;
            SimulationsListBadge = simulationsListBadge;
            SimulationsListInstruction = simulationsListInstruction;
            Stage3DOpenBadge = stage3DOpenBadge;
            Stage3DClosedBadge = stage3DClosedBadge;
            Stage3DClosedInstruction = stage3DClosedInstruction;
            AxisPrompts = axisPrompts;
        }
    }

    public readonly struct CraneStateDto
    {
        public readonly float NormalizedX;
        public readonly float NormalizedY;
        public readonly int CoordX;
        public readonly int CoordY;
        public readonly CraneMoveAxis ActiveAxis;
        public readonly bool IsMoving;
        public readonly int ResetCount;
        public readonly string AxisBadge;
        public readonly string Instruction;

        public CraneStateDto(
            float normalizedX,
            float normalizedY,
            int coordX,
            int coordY,
            CraneMoveAxis activeAxis,
            bool isMoving,
            int resetCount,
            string axisBadge,
            string instruction)
        {
            NormalizedX = normalizedX;
            NormalizedY = normalizedY;
            CoordX = coordX;
            CoordY = coordY;
            ActiveAxis = activeAxis;
            IsMoving = isMoving;
            ResetCount = resetCount;
            AxisBadge = axisBadge;
            Instruction = instruction;
        }
    }
}
