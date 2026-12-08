using MmoRpg.Bases;

namespace MmoRpg.Buildings
{
    public sealed class Laboratory : Building
    {
        internal const int ResearchCost = 100;
        public override int ConstructionCost => 150;

        public Laboratory(Base ownerBase) : base(ownerBase)
        {
        }

        private Laboratory(Laboratory other, Base ownerBase) : base(other, ownerBase)
        {
        }

        public bool Research(ResearchType research)
        {
            return OwnerBase.CompleteResearch(this, research);
        }

        public override string GetBuildingType()
        {
            return nameof(Laboratory);
        }

        public override Building Clone(Base ownerBase)
        {
            return new Laboratory(this, ownerBase);
        }
    }
}
