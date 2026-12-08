using MmoRpg.Strategies;
using MmoRpg.Units;

namespace MmoRpg.NeutralObjects
{
    public sealed class EnergySource : NeutralObject
    {
        public EnergySource() : base(new HealStrategy())
        {
        }

        protected override bool PrepareInteraction(Unit unit)
        {
            return unit.CurrentHealth < unit.MaxHealth;
        }

        public bool Heal(Unit unit)
        {
            return Interact(unit);
        }
        public override NeutralObject Clone()
        {
            return new EnergySource();
        }
    }
}
