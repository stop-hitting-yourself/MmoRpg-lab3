using MmoRpg.Strategies;
using MmoRpg.Units;

namespace MmoRpg.NeutralObjects
{
    public sealed class Altar : NeutralObject
    {
        private static readonly IInteractionStrategy infantryBuff = new InfantryBuffStrategy();
        private static readonly IInteractionStrategy archerBuff = new ArcherBuffStrategy();
        private static readonly IInteractionStrategy cavalryBuff = new CavalryBuffStrategy();
        private readonly HashSet<Guid> empoweredUnits = new HashSet<Guid>();

        public Altar() : base(infantryBuff) { }

        private Altar(Altar other) : this()
        {
            empoweredUnits.UnionWith(other.empoweredUnits);
        }

        protected override bool PrepareInteraction(Unit unit)
        {
            if (empoweredUnits.Contains(unit.Id))
                return false;

            if (unit is Infantry)
                SetStrategy(infantryBuff);
            else if (unit is Archer)
                SetStrategy(archerBuff);
            else if (unit is Cavalry)
                SetStrategy(cavalryBuff);
            else
                return false;
            return true;
        }

        protected override void OnApplied(Unit unit)
        {
            empoweredUnits.Add(unit.Id);
        }
        public bool Empower(Unit unit)
        {
            return Interact(unit);
        }
        public override NeutralObject Clone()
        {
            return new Altar(this);
        }
    }
}
