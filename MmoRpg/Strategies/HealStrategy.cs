using MmoRpg.Units;

namespace MmoRpg.Strategies
{
    public sealed class HealStrategy : IInteractionStrategy
    {
        public void Apply(Unit unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));
            unit.TakeHeal(50);
        }
    }
}
