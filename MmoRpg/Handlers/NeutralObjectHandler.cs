using MmoRpg.Commands;
using MmoRpg.Game;
using MmoRpg.NeutralObjects;

namespace MmoRpg.Handlers
{
    internal class NeutralObjectHandler : Handler
    {
        public NeutralObjectHandler(GameFacade game) : base(game)
        {
        }

        protected override bool Recognizes(string name)
        {
            return name == "placeobject" || name == "removeobject" || name == "interact";
        }

        protected override string Execute(string name, string[] args)
        {
            switch (name)
            {
                case "placeobject":
                {
                    Require(args, 4, "placeobject <chest|trap|altar|energy> <x> <y>");
                    PlaceNeutralObjectCommand command = new PlaceNeutralObjectCommand(Game, ParseObject(args[1]), Number(args[2]), Number(args[3]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "removeobject":
                {
                    Require(args, 3, "removeobject <x> <y>");
                    RemoveNeutralObjectCommand command = new RemoveNeutralObjectCommand(Game, Number(args[1]), Number(args[2]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "interact":
                {
                    Require(args, 2, "interact <unitId>");
                    InteractCommand command = new InteractCommand(Game, Id(args[1]));
                    command.Execute();
                    return Result(command.Result);
                }
                default: throw new InvalidOperationException("Обработчик не распознал команду.");
            }
        }

        private static NeutralObject ParseObject(string type)
        {
            switch (type.ToLowerInvariant())
            {
                case "chest": return new TreasureChest();
                case "trap": return new Trap();
                case "altar": return new Altar();
                case "energy": return new EnergySource();
                default: throw new FormatException($"Неизвестный нейтральный объект: {type}.");
            }
        }
    }
}
