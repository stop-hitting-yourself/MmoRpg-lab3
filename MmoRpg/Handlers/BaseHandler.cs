using MmoRpg.Commands;
using MmoRpg.Game;

namespace MmoRpg.Handlers
{
    internal class BaseHandler : Handler
    {
        public BaseHandler(GameFacade game) : base(game)
        {
        }

        protected override bool Recognizes(string name)
        {
            return name == "base" || name == "recruit";
        }

        protected override string Execute(string name, string[] args)
        {
            switch (name)
            {
                case "base":
                {
                    Require(args, 7, "base <x> <y> <health> <armor> <resources> <unitLimit>");
                    CreateBaseCommand command = new CreateBaseCommand(Game, Number(args[1]), Number(args[2]), Number(args[3]), Number(args[4]), Number(args[5]), Number(args[6]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "recruit":
                {
                    Require(args, 5, "recruit <baseId> <type> <x> <y>");
                    CreateUnitCommand command = new CreateUnitCommand(Game, Factory(args[2]), Number(args[3]), Number(args[4]), Id(args[1]));
                    command.Execute();
                    return Result(command.Result);
                }
                default: throw new InvalidOperationException("Обработчик не распознал команду.");
            }
        }
    }
}
