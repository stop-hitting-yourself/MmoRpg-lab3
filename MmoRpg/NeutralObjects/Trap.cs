using MmoRpg.Strategies;
using MmoRpg.Units;

namespace MmoRpg.NeutralObjects
{
    public sealed class Trap : NeutralObject
    {
        public Trap() : base(new DamageStrategy()) { }
        private Trap(Trap other) : base(other, new DamageStrategy()) { }

        protected override bool IsSingleUse => true;
        protected override bool ConsumeBeforeEffect => true;
        protected override bool PrepareInteraction(Unit unit)
        {
            return DamageStrategy.GetDamage(unit) > 0;
        }
        public bool Trigger(Unit unit)
        {
            return Interact(unit);
        }
        public override NeutralObject Clone()
        {
            return new Trap(this);
        }
    }
}
