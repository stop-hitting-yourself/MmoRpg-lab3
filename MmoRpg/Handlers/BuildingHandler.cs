using MmoRpg.Commands;
using MmoRpg.Game;

namespace MmoRpg.Handlers
{
    internal class BuildingHandler : Handler
    {
        public BuildingHandler(GameFacade game) : base(game)
        {
        }

        protected override bool Recognizes(string name)
        {
            return name == "build" || name == "produce" || name == "heal";
        }

        protected override string Execute(string name, string[] args)
        {
            switch (name)
            {
                case "build":
                {
                    Require(args, 5, "build <baseId> <barracks|laboratory|hospital> <x> <y>");
                    BuildBuildingCommand command = new BuildBuildingCommand(Game, Id(args[1]), ParseBuilding(args[2]), Number(args[3]), Number(args[4]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "produce":
                {
                    Require(args, 5, "produce <barracksId> <type> <x> <y>");
                    ProduceUnitCommand command = new ProduceUnitCommand(Game, Id(args[1]), Factory(args[2]), Number(args[3]), Number(args[4]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "heal":
                {
                    Require(args, 3, "heal <hospitalId> <unitId>");
                    HealCommand command = new HealCommand(Game, Id(args[1]), Id(args[2]));
                    command.Execute();
                    return Result(command.Result);
                }
                default: throw new InvalidOperationException("Обработчик не распознал команду.");
            }
        }

        private static BuildingType ParseBuilding(string type)
        {
            switch (type.ToLowerInvariant())
            {
                case "barracks": return BuildingType.Barracks;
                case "laboratory": return BuildingType.Laboratory;
                case "hospital": return BuildingType.Hospital;
                default: throw new FormatException($"Неизвестный тип здания: {type}.");
            }
        }
    }
}
