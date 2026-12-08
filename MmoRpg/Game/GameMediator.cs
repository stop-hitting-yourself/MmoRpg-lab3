using MmoRpg.Bases;
using MmoRpg.Buildings;
using MmoRpg.Factories;
using MmoRpg.Field;
using MmoRpg.NeutralObjects;
using MmoRpg.Units;

namespace MmoRpg.Game
{
    public sealed class GameMediator
    {
        internal Base? FindBase(GameField field, Guid baseId)
        {
            for (int x = 0; x < field.Width; x++)
            {
                for (int y = 0; y < field.Height; y++)
                {
                    Base? owner = field.GetBase(x, y);
                    if (owner != null && owner.Id == baseId)
                        return owner;
                }
            }
            return null;
        }

        public bool CreateUnit(GameField field, Guid baseId, UnitFactory factory, int x, int y)
        {
            Base? owner = FindBase(field, baseId);
            return owner != null && owner.CreateUnit(factory, x, y);
        }

        public bool Interact(GameField field, Guid unitId)
        {
            Unit? unit = field.GetUnit(unitId);
            if (unit == null)
                return false;

            NeutralObject? neutralObject = field.GetNeutralObjectAt(unit.X, unit.Y);
            return neutralObject != null && neutralObject.Interact(unit);
        }

        public bool CollectResources(GameField field, Guid unitId)
        {
            Unit? unit = field.GetUnit(unitId);
            if (unit == null)
                return false;

            return field.GetNeutralObjectAt(unit.X, unit.Y) is TreasureChest chest && chest.Collect(unit);
        }

        internal bool BuildBarracks(GameField field, Guid baseId, int x, int y)
        {
            Base? owner = FindBase(field, baseId);
            return owner != null && owner.Build(new Barracks(owner), x, y);
        }

        internal bool BuildLaboratory(GameField field, Guid baseId, int x, int y)
        {
            Base? owner = FindBase(field, baseId);
            return owner != null && owner.Build(new Laboratory(owner), x, y);
        }

        internal bool BuildHospital(GameField field, Guid baseId, int x, int y)
        {
            Base? owner = FindBase(field, baseId);
            return owner != null && owner.Build(new Hospital(owner), x, y);
        }


        public bool TransferResources(GameField field, Guid baseId, Guid buildingId, int amount)
        {
            Base? owner = FindBase(field, baseId);
            Building? building = field.GetBuilding(buildingId);
            return owner != null && building != null && owner.TransferResources(building, amount);
        }

        public bool ProduceUnit(GameField field, Guid buildingId, UnitFactory factory, int x, int y)
        {
            return field.GetBuilding(buildingId) is Barracks barracks && barracks.ProduceUnit(factory, x, y);
        }

        public bool Research(GameField field, Guid buildingId, ResearchType research)
        {
            return field.GetBuilding(buildingId) is Laboratory laboratory && laboratory.Research(research);
        }

        public bool HealAtHospital(GameField field, Guid buildingId, Guid unitId)
        {
            Unit? unit = field.GetUnit(unitId);
            return unit != null && field.GetBuilding(buildingId) is Hospital hospital && hospital.Heal(unit);
        }
    }
}
