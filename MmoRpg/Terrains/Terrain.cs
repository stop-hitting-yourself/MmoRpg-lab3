using MmoRpg.Units;

namespace MmoRpg.Terrains
{
    public abstract class Terrain
    {
        public virtual string Kind => GetType().Name;

        public abstract bool CanPass(Unit unit);
        public double GetSpeedMultiplier(Unit unit)
        {
            EnsurePassable(unit);
            return CalculateSpeedMultiplier(unit);
        }

        public int GetArmorBonus(Unit unit)
        {
            EnsurePassable(unit);
            return CalculateArmorBonus(unit);
        }

        protected abstract double CalculateSpeedMultiplier(Unit unit);
        protected abstract int CalculateArmorBonus(Unit unit);

        private void EnsurePassable(Unit unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));
            if (!CanPass(unit))
                throw new InvalidOperationException("Местность непроходима для этого юнита");
        }
    }
}
