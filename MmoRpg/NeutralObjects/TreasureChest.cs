using MmoRpg.Strategies;
using MmoRpg.Units;

namespace MmoRpg.NeutralObjects
{
    public sealed class TreasureChest : NeutralObject
    {
        public TreasureChest() : base(new ResourceStrategy()) { }
        private TreasureChest(TreasureChest other) : base(other, new ResourceStrategy()) { }

        protected override bool IsSingleUse => true;
        protected override bool PrepareInteraction(Unit unit)
        {
            return unit.OwnerBase != null;
        }
        public bool Collect(Unit unit)
        {
            return Interact(unit);
        }
        public override NeutralObject Clone()
        {
            return new TreasureChest(this);
        }
    }
}
