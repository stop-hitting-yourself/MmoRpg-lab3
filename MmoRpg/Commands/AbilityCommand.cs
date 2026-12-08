using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public enum UnitAbility
    {
        RaiseShield,
        LowerShield,
        SwitchDamageType,
        HealSelf
    }

    public sealed class AbilityCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid unitId;
        private readonly UnitAbility ability;

        public bool? Result { get; private set; }

        public AbilityCommand(GameFacade game, Guid unitId, UnitAbility ability)
        {
            this.game = game;
            this.unitId = unitId;
            this.ability = ability;
        }

        public void Execute()
        {
            switch (ability)
            {
                case UnitAbility.RaiseShield:
                    Result = game.SetShield(unitId, true);
                    break;
                case UnitAbility.LowerShield:
                    Result = game.SetShield(unitId, false);
                    break;
                case UnitAbility.SwitchDamageType:
                    Result = game.SwitchDamageType(unitId);
                    break;
                case UnitAbility.HealSelf:
                    Result = game.HealSelf(unitId);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(ability));
            }
        }
    }
}
