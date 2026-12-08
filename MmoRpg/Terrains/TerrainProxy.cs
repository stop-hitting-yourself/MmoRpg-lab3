using MmoRpg.Units;

namespace MmoRpg.Terrains
{
    public sealed class TerrainProxy : Terrain
    {
        private readonly Terrain terrain;

        public TerrainProxy(Terrain terrain)
        {
            if (terrain == null)
                throw new ArgumentNullException(nameof(terrain));
            this.terrain = terrain is TerrainProxy proxy ? proxy.terrain : terrain;
        }

        public override string Kind => terrain.Kind;

        public override bool CanPass(Unit unit)
        {
            return terrain.CanPass(unit);
        }

        protected override double CalculateSpeedMultiplier(Unit unit)
        {
            return terrain.GetSpeedMultiplier(unit);
        }
        protected override int CalculateArmorBonus(Unit unit)
        {
            return terrain.GetArmorBonus(unit);
        }
    }
}
