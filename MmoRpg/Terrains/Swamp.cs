using MmoRpg.Units;

namespace MmoRpg.Terrains
{
    public sealed class Swamp : Terrain
    {
        public override bool CanPass(Unit unit)
        {
            return true;
        }
        protected override double CalculateSpeedMultiplier(Unit unit)
        {
            return 0.5;
        }
        protected override int CalculateArmorBonus(Unit unit)
        {
            return 0;
        }
    }
}
