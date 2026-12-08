using MmoRpg.Units;

namespace MmoRpg.Strategies
{
    public sealed class InfantryBuffStrategy : IInteractionStrategy
    {
        public void Apply(Unit unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));
            if (unit.IsAlive)
                unit.IncreaseArmor(15);
        }
    }
}
