using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public enum BuildingType
    {
        Barracks,
        Laboratory,
        Hospital
    }

    public sealed class BuildBuildingCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid baseId;
        private readonly BuildingType type;
        private readonly int x;
        private readonly int y;

        public bool? Result { get; private set; }

        public BuildBuildingCommand(GameFacade game, Guid baseId, BuildingType type, int x, int y)
        {
            this.game = game;
            this.baseId = baseId;
            this.type = type;
            this.x = x;
            this.y = y;
        }

        public void Execute()
        {
            switch (type)
            {
                case BuildingType.Barracks:
                    Result = game.BuildBarracks(baseId, x, y);
                    break;
                case BuildingType.Laboratory:
                    Result = game.BuildLaboratory(baseId, x, y);
                    break;
                case BuildingType.Hospital:
                    Result = game.BuildHospital(baseId, x, y);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }
    }
}
