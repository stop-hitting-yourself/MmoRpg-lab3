using MmoRpg.Attributes;
using MmoRpg.Units;

namespace MmoRpg.Strategies
{
    public sealed class DamageStrategy : IInteractionStrategy
    {
        internal static int GetDamage(Unit unit)
        {
            return Armor.ReduceDamage(30, unit.EffectiveArmor);
        }

        public void Apply(Unit unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));
            if (unit.IsAlive)
                unit.TakeDamage(GetDamage(unit));
        }
    }
}
