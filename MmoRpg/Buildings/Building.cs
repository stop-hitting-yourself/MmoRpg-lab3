using MmoRpg.Bases;
using MmoRpg.Field;

namespace MmoRpg.Buildings
{
    public abstract class Building
    {
        public Guid Id { get; }
        public int X { get; private set; } = -1;
        public int Y { get; private set; } = -1;
        public Base OwnerBase { get; }
        public GameField? Field { get; private set; }
        public int Resources { get; private set; }
        public abstract int ConstructionCost { get; }

        protected Building(Base ownerBase)
        {
            if (ownerBase == null)
                throw new ArgumentNullException(nameof(ownerBase));

            OwnerBase = ownerBase;
            Id = Guid.NewGuid();
        }

        protected Building(Building other, Base ownerBase)
        {
            if (ownerBase == null)
                throw new ArgumentNullException(nameof(ownerBase));

            OwnerBase = ownerBase;
            Id = other.Id;
            Resources = other.Resources;
        }

        internal void SetPosition(GameField? field, int x, int y)
        {
            Field = field;
            X = x;
            Y = y;
        }

        internal bool CanOperate(int cost)
        {
            return Field != null && Field == OwnerBase.Field && OwnerBase.IsAlive && Resources >= cost;
        }

        internal void AddResources(int amount)
        {
            Resources = checked(Resources + amount);
        }

        internal void SpendResources(int amount)
        {
            if (amount < 0 || amount > Resources)
                throw new ArgumentOutOfRangeException(nameof(amount));
            Resources -= amount;
        }

        protected bool IsAdjacent(int x, int y)
        {
            return Math.Abs((long)X - x) + Math.Abs((long)Y - y) == 1;
        }

        public abstract string GetBuildingType();
        public abstract Building Clone(Base ownerBase);
    }
}
