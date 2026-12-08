using MmoRpg.Commands;
using MmoRpg.Game;
using MmoRpg.Field;
using MmoRpg.Terrains;

namespace MmoRpg.Handlers
{
    internal class FieldHandler : Handler
    {
        private GameField? copy;

        public FieldHandler(GameFacade game) : base(game)
        {
        }

        protected override bool Recognizes(string name)
        {
            return name == "field" || name == "copy" || name == "use" || name == "clear" || name == "terrain";
        }

        protected override string Execute(string name, string[] args)
        {
            switch (name)
            {
                case "field":
                {
                    Require(args, 4, "field <width> <height> <unitLimit>");
                    ICommand command = new CreateFieldCommand(Game, Number(args[1]), Number(args[2]), Number(args[3]));
                    command.Execute();
                    copy = null;
                    return "Поле создано.";
                }
                case "copy":
                {
                    Require(args, 1, "copy");
                    StatsCommand command = new StatsCommand(Game);
                    command.Execute();
                    copy = command.Result;
                    return "Копия поля сохранена.";
                }
                case "use":
                {
                    Require(args, 1, "use");
                    if (copy == null)
                        return "Сначала создайте копию командой copy.";

                    StatsCommand snapshot = new StatsCommand(Game);
                    snapshot.Execute();
                    ICommand command = new UseFieldCommand(Game, copy);
                    command.Execute();
                    copy = snapshot.Result;
                    return "Поле переключено.";
                }
                case "clear":
                {
                    Require(args, 1, "clear");
                    ClearFieldCommand command = new ClearFieldCommand(Game);
                    command.Execute();
                    return "Команда выполнена.";
                }
                case "terrain":
                {
                    Require(args, 4, "terrain <plain|forest|swamp> <x> <y>");
                    SetTerrainCommand command = new SetTerrainCommand(Game, Number(args[2]), Number(args[3]), ParseTerrain(args[1]));
                    command.Execute();
                    return Result(command.Result);
                }
                default: throw new InvalidOperationException("Обработчик не распознал команду.");
            }
        }

        private static Terrain ParseTerrain(string type)
        {
            switch (type.ToLowerInvariant())
            {
                case "plain": return new Plain();
                case "forest": return new Forest();
                case "swamp": return new Swamp();
                default: throw new FormatException($"Неизвестная местность: {type}.");
            }
        }
    }
}
