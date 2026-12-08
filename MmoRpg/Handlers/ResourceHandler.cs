using MmoRpg.Commands;
using MmoRpg.Game;

namespace MmoRpg.Handlers
{
    internal class ResourceHandler : Handler
    {
        public ResourceHandler(GameFacade game) : base(game)
        {
        }

        protected override bool Recognizes(string name)
        {
            return name == "collect" || name == "addresources" || name == "distribute";
        }

        protected override string Execute(string name, string[] args)
        {
            switch (name)
            {
                case "collect":
                {
                    Require(args, 2, "collect <unitId>");
                    CollectResourceCommand command = new CollectResourceCommand(Game, Id(args[1]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "addresources":
                {
                    Require(args, 3, "addresources <baseId> <amount>");
                    AddBaseResourcesCommand command = new AddBaseResourcesCommand(Game, Id(args[1]), Number(args[2]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "distribute":
                {
                    Require(args, 4, "distribute <baseId> <buildingId> <amount>");
                    DistributeResourcesCommand command = new DistributeResourcesCommand(Game, Id(args[1]), Id(args[2]), Number(args[3]));
                    command.Execute();
                    return Result(command.Result);
                }
                default: throw new InvalidOperationException("Обработчик не распознал команду.");
            }
        }
    }
}
