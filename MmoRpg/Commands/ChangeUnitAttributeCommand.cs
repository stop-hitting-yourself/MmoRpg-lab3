using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public enum UnitAttribute
    {
        Health,
        Armor,
        Attack,
        MagicResistance
    }

    public sealed class ChangeUnitAttributeCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid unitId;
        private readonly UnitAttribute attribute;
        private readonly int change;

        public bool? Result { get; private set; }

        public ChangeUnitAttributeCommand(GameFacade game, Guid unitId, UnitAttribute attribute, int change)
        {
            this.game = game;
            this.unitId = unitId;
            this.attribute = attribute;
            this.change = change;
        }

        public void Execute()
        {
            switch (attribute)
            {
                case UnitAttribute.Health:
                    Result = game.ChangeHealth(unitId, change);
                    break;
                case UnitAttribute.Armor:
                    Result = game.ChangeArmor(unitId, change);
                    break;
                case UnitAttribute.Attack:
                    Result = game.ChangeAttack(unitId, change);
                    break;
                case UnitAttribute.MagicResistance:
                    Result = game.ChangeMagicResistance(unitId, change);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(attribute));
            }
        }
    }
}
