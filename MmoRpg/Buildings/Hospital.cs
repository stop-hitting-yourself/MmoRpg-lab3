using MmoRpg.Bases;
using MmoRpg.Strategies;
using MmoRpg.Units;

namespace MmoRpg.Buildings
{
    public sealed class Hospital : Building
    {
        private const int HealCost = 20;
        public override int ConstructionCost => 100;

        public Hospital(Base ownerBase) : base(ownerBase)
        {
        }

        private Hospital(Hospital other, Base ownerBase) : base(other, ownerBase)
        {
        }

        public bool Heal(Unit unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));

            if (!CanOperate(HealCost) || unit.Field != Field || unit.OwnerBase != OwnerBase ||
                !unit.IsAlive || unit.CurrentHealth == unit.MaxHealth || !IsAdjacent(unit.X, unit.Y))
                return false;

            new HealStrategy().Apply(unit);
            SpendResources(HealCost);
            return true;
        }

        public override string GetBuildingType()
        {
            return nameof(Hospital);
        }

        public override Building Clone(Base ownerBase)
        {
            return new Hospital(this, ownerBase);
        }
    }
}
