using MmoRpg.Commands;
using MmoRpg.Game;
using MmoRpg.Bases;

namespace MmoRpg.Handlers
{
    internal class ResearchHandler : Handler
    {
        public ResearchHandler(GameFacade game) : base(game)
        {
        }

        protected override bool Recognizes(string name)
        {
            return name is "research";
        }

        protected override string Execute(string name, string[] args)
        {
            switch (name)
            {
                case "research":
                {
                    Require(args, 3, "research <laboratoryId> <attack|armor>");
                    ResearchCommand command = new ResearchCommand(Game, Id(args[1]), ParseResearch(args[2]));
                    command.Execute();
                    return Result(command.Result);
                }
                default: throw new InvalidOperationException("Обработчик не распознал команду.");
            }
        }

        private static ResearchType ParseResearch(string type)
        {
            switch (type.ToLowerInvariant())
            {
                case "attack": return ResearchType.AttackUpgrade;
                case "armor": return ResearchType.ArmorUpgrade;
                default: throw new FormatException($"Неизвестный тип исследования: {type}.");
            }
        }
    }
}
