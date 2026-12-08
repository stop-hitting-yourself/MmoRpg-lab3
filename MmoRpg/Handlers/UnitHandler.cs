using MmoRpg.Commands;
using MmoRpg.Game;

namespace MmoRpg.Handlers
{
    internal class UnitHandler : Handler
    {
        public UnitHandler(GameFacade game) : base(game)
        {
        }

        protected override bool Recognizes(string name)
        {
            return name == "create" || name == "move" || name == "attack" || name == "remove" || name == "ability" || name == "change";
        }

        protected override string Execute(string name, string[] args)
        {
            switch (name)
            {
                case "create":
                {
                    Require(args, 4, "create <type> <x> <y>");
                    CreateUnitCommand command = new CreateUnitCommand(Game, Factory(args[1]), Number(args[2]), Number(args[3]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "move":
                {
                    Require(args, 4, "move <unitId> <x> <y>");
                    MoveUnitCommand command = new MoveUnitCommand(Game, Id(args[1]), Number(args[2]), Number(args[3]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "attack":
                {
                    Require(args, 3, "attack <attackerId> <targetId>");
                    AttackCommand command = new AttackCommand(Game, Id(args[1]), Id(args[2]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "remove":
                {
                    Require(args, 2, "remove <unitId>");
                    RemoveUnitCommand command = new RemoveUnitCommand(Game, Id(args[1]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "ability":
                {
                    Require(args, 3, "ability <unitId> <raise|lower|switch|selfheal>");
                    AbilityCommand command = new AbilityCommand(Game, Id(args[1]), ParseAbility(args[2]));
                    command.Execute();
                    return Result(command.Result);
                }
                case "change":
                {
                    Require(args, 4, "change <unitId> <health|armor|attack|resistance> <amount>");
                    ChangeUnitAttributeCommand command = new ChangeUnitAttributeCommand(Game, Id(args[1]), ParseAttribute(args[2]), Number(args[3]));
                    command.Execute();
                    return Result(command.Result);
                }
                default: throw new InvalidOperationException("Обработчик не распознал команду.");
            }
        }

        private static UnitAbility ParseAbility(string type)
        {
            switch (type.ToLowerInvariant())
            {
                case "raise": return UnitAbility.RaiseShield;
                case "lower": return UnitAbility.LowerShield;
                case "switch": return UnitAbility.SwitchDamageType;
                case "selfheal": return UnitAbility.HealSelf;
                default: throw new FormatException($"Неизвестная способность: {type}.");
            }
        }

        private static UnitAttribute ParseAttribute(string type)
        {
            switch (type.ToLowerInvariant())
            {
                case "health": return UnitAttribute.Health;
                case "armor": return UnitAttribute.Armor;
                case "attack": return UnitAttribute.Attack;
                case "resistance": return UnitAttribute.MagicResistance;
                default: throw new FormatException($"Неизвестная характеристика: {type}.");
            }
        }
    }
}
