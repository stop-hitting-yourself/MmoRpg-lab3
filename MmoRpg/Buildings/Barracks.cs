using MmoRpg.Bases;
using MmoRpg.Factories;

namespace MmoRpg.Buildings
{
    public sealed class Barracks : Building
    {
        internal const int UnitCost = 50;
        public override int ConstructionCost => 100;

        public Barracks(Base ownerBase) : base(ownerBase)
        {
        }

        private Barracks(Barracks other, Base ownerBase) : base(other, ownerBase)
        {
        }

        public bool ProduceUnit(UnitFactory factory, int x, int y)
        {
            return OwnerBase.CreateUnit(factory, x, y, this);
        }

        internal bool CanProduceAt(int x, int y)
        {
            return CanOperate(UnitCost) && IsAdjacent(x, y);
        }

        public override string GetBuildingType()
        {
            return nameof(Barracks);
        }

        public override Building Clone(Base ownerBase)
        {
            return new Barracks(this, ownerBase);
        }
    }
}
