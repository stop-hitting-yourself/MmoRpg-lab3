using MmoRpg.Units;

namespace MmoRpg.Terrains
{
    public sealed class Forest : Terrain
    {
        public override bool CanPass(Unit unit)
        {
            return unit is not Cavalry;
        }
        protected override double CalculateSpeedMultiplier(Unit unit)
        {
            return 0.75;
        }
        protected override int CalculateArmorBonus(Unit unit)
        {
            return 10;
        }
    }
}
