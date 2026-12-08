using MmoRpg.Units;

namespace MmoRpg.Strategies
{
    public sealed class ResourceStrategy : IInteractionStrategy
    {
        public void Apply(Unit unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));
            if (unit.IsAlive && unit.OwnerBase != null)
                unit.OwnerBase.AddResources(100);
        }
    }
}
