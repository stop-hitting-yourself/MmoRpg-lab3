using System.Collections;
using MmoRpg.Units;
using MmoRpg.Factories;
using MmoRpg.Bases;
using MmoRpg.Buildings;
using MmoRpg.Terrains;
using MmoRpg.NeutralObjects;
using MmoRpg.Observers;

namespace MmoRpg.Field
{
    public class GameField : IEnumerable<Unit>
    {
        private Unit?[,] units;
        private readonly Base?[,] bases;
        private readonly Building?[,] buildings;
        private readonly TerrainMap terrainMap;
        private readonly int maxUnits;
        private int unitCount;

        public int Width { get; private set; }
        public int Height { get; private set; }

        public int Size => unitCount;
        public int UnitLimit => maxUnits;
        public bool Empty => unitCount == 0;

        public GameField(int width, int height, int maxUnits)
        {
            if (width <= 0 || height <= 0)
            {
                throw new ArgumentException("Ширина и высота игрового поля должны быть положительными");
            }

            if ((long)width * height > Array.MaxLength)
                throw new ArgumentException("Размер игрового поля превышает допустимый предел");

            if (maxUnits < 0 || maxUnits > (long)width * height)
            {
                throw new ArgumentException("Недопустимое максимальное количество юнитов");
            }

            Width = width;
            Height = height;

            this.maxUnits = maxUnits;
            unitCount = 0;

            units = new Unit?[width, height];
            bases = new Base?[width, height];
            buildings = new Building?[width, height];
            terrainMap = new TerrainMap(width, height);
        }

        public GameField(GameField other)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            Width = other.Width;
            Height = other.Height;

            maxUnits = other.maxUnits;
            unitCount = 0;

            units = new Unit?[Width, Height];
            bases = new Base?[Width, Height];
            buildings = new Building?[Width, Height];
            terrainMap = new TerrainMap(other.terrainMap);

            foreach (Base? originalBase in other.bases)
            {
                if (originalBase != null)
                    PlaceBase(new Base(originalBase), originalBase.X, originalBase.Y);
            }

            foreach (Building originalBuilding in other.GetBuildings())
            {
                Base owner = originalBuilding.OwnerBase;
                Building copy = originalBuilding.Clone(GetCopiedOwner(owner));
                PlaceBuilding(copy, originalBuilding.X, originalBuilding.Y);
            }

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Unit? original = other.units[x, y];

                    if (original != null)
                    {
                        Unit copy = original.Clone();

                        PlaceUnit(copy, x, y);
                        if (copy.IsAlive && original.OwnerBase is Base owner)
                            GetCopiedOwner(owner).Register(copy);
                    }
                }
            }
        }

        private Base GetCopiedOwner(Base owner)
        {
            Base? copy = bases[owner.X, owner.Y];
            if (copy == null)
                throw new InvalidOperationException("В копии поля отсутствует база владельца.");
            return copy;
        }

        public bool CreateUnit(UnitFactory factory, int x, int y)
        {
            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            if (!CanPlaceUnitAt(x, y))
            {
                return false;
            }

            Unit unit = factory.CreateUnit();

            return PlaceUnit(unit, x, y);
        }

        private bool IsInside(int x, int y)
        {
            return x >= 0 && x < Width &&
                   y >= 0 && y < Height;
        }

        private bool IsFree(int x, int y)
        {
            return IsInside(x, y) && units[x, y] == null && bases[x, y] == null && buildings[x, y] == null;
        }

        internal bool CanPlaceUnitAt(int x, int y)
        {
            return unitCount < maxUnits && IsFree(x, y);
        }

        public Terrain GetTerrain(int x, int y)
        {
            return terrainMap.GetTerrain(x, y);
        }

        public NeutralObject? GetNeutralObjectAt(int x, int y)
        {
            return terrainMap.GetNeutralObjectAt(x, y);
        }

        public bool PlaceNeutralObject(NeutralObject neutralObject, int x, int y)
        {
            if (neutralObject == null)
                throw new ArgumentNullException(nameof(neutralObject));
            return IsInside(x, y) && bases[x, y] == null && buildings[x, y] == null &&
                terrainMap.PlaceNeutralObject(neutralObject, x, y);
        }

        public bool RemoveNeutralObjectAt(int x, int y)
        {
            return terrainMap.RemoveNeutralObjectAt(x, y);
        }

        public bool SetTerrain(int x, int y, Terrain terrain)
        {
            if (terrain == null)
                throw new ArgumentNullException(nameof(terrain));
            if (!IsInside(x, y) || bases[x, y] != null || buildings[x, y] != null)
                return false;

            Terrain proxy = terrain is TerrainProxy ? terrain : new TerrainProxy(terrain);
            if (units[x, y] is Unit unit && !proxy.CanPass(unit))
                return false;

            terrainMap.SetTerrain(x, y, proxy);
            return true;
        }

        public Base? GetBase(int x, int y)
        {
            return IsInside(x, y) ? bases[x, y] : null;
        }

        public bool PlaceBase(Base gameBase, int x, int y)
        {
            if (gameBase == null)
                throw new ArgumentNullException(nameof(gameBase));
            if (gameBase.Field != null || !IsFree(x, y) || GetNeutralObjectAt(x, y) != null)
                return false;

            bases[x, y] = gameBase;
            gameBase.SetPosition(this, x, y);
            return true;
        }

        public Unit? GetUnit(int x, int y)
        {
            if (!IsInside(x, y))
            {
                return null;
            }

            return units[x, y];
        }

        internal bool PlaceBuilding(Building building, int x, int y)
        {
            if (building == null)
                throw new ArgumentNullException(nameof(building));

            if (building.Field != null || building.OwnerBase.Field != this)
                return false;
            if (!IsFree(x, y) || GetNeutralObjectAt(x, y) != null)
                return false;
            if (GetTerrain(x, y).Kind != nameof(Plain) || GetBuilding(building.Id) != null)
                return false;

            buildings[x, y] = building;
            building.SetPosition(this, x, y);
            return true;
        }

        public Building? GetBuilding(int x, int y)
        {
            if (!IsInside(x, y))
                return null;
            return buildings[x, y];
        }

        public Building? GetBuilding(Guid id)
        {
            foreach (Building building in GetBuildings())
            {
                if (building.Id == id)
                    return building;
            }
            return null;
        }

        public IEnumerable<Building> GetBuildings()
        {
            foreach (Building? building in buildings)
            {
                if (building != null)
                    yield return building;
            }
        }

        public Unit? GetUnit(Guid id)
        {
            foreach (Unit? unit in units)
            {
                if (unit != null && unit.Id == id)
                {
                    return unit;
                }
            }

            return null;
        }

        public bool PlaceUnit(Unit unit, int x, int y)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (unit.Field != null || unit.OwnerBase != null)
            {
                return false;
            }

            if (!CanPlaceUnitAt(x, y) || !GetTerrain(x, y).CanPass(unit) || GetUnit(unit.Id) != null)
            {
                return false;
            }

            units[x, y] = unit;
            unit.SetPosition(this, x, y);
            unitCount++;

            return true;
        }

        public bool CanMoveTo(Unit unit, int newX, int newY)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (unit.Field != this)
            {
                return false;
            }

            if (!IsInside(unit.X, unit.Y))
            {
                return false;
            }

            if (units[unit.X, unit.Y] != unit)
            {
                return false;
            }

            return IsFree(newX, newY) && GetTerrain(newX, newY).CanPass(unit);
        }

        public bool MoveUnit(Unit unit, int newX, int newY)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (!unit.IsAlive)
            {
                return false;
            }

            if (!CanMoveTo(unit, newX, newY))
            {
                return false;
            }

            units[unit.X, unit.Y] = null;
            units[newX, newY] = unit;

            unit.SetPosition(this, newX, newY);

            return true;
        }

        public bool RemoveUnit(Unit unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (unit.Field != this)
            {
                return false;
            }

            if (!IsInside(unit.X, unit.Y))
            {
                return false;
            }

            if (units[unit.X, unit.Y] != unit)
            {
                return false;
            }

            units[unit.X, unit.Y] = null;
            unit.SetPosition(null, -1, -1);
            unitCount--;
            if (unit.OwnerBase != null)
                unit.OwnerBase.Detach(unit);

            return true;
        }

        public bool ReplaceUnit(Unit oldUnit, Unit newUnit)
        {
            if (oldUnit == null)
            {
                throw new ArgumentNullException(nameof(oldUnit));
            }

            if (newUnit == null)
            {
                throw new ArgumentNullException(nameof(newUnit));
            }

            if (oldUnit.Field != this || newUnit.Field != null || newUnit.OwnerBase != null)
            {
                return false;
            }

            int x = oldUnit.X;
            int y = oldUnit.Y;

            if (!IsInside(x, y) || units[x, y] != oldUnit || !GetTerrain(x, y).CanPass(newUnit))
            {
                return false;
            }

            if (newUnit.Id != oldUnit.Id && GetUnit(newUnit.Id) != null)
            {
                return false;
            }

            Base? owner = oldUnit.OwnerBase;
            if (owner != null && newUnit.IsAlive && !owner.CanApplyResearch(newUnit))
                return false;

            units[x, y] = newUnit;

            oldUnit.SetPosition(null, -1, -1);
            newUnit.SetPosition(this, x, y);
            if (owner != null)
            {
                owner.Detach(oldUnit);
                if (newUnit.IsAlive)
                {
                    owner.ApplyResearch(newUnit);
                    owner.Register(newUnit);
                    newUnit.Notify(new UnitEvent(UnitEventType.Created, newUnit.Id));
                }
            }

            return true;
        }

        public void Clear()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    terrainMap.RemoveNeutralObjectAt(x, y);
                    if (buildings[x, y] is Building building)
                    {
                        building.SetPosition(null, -1, -1);
                        buildings[x, y] = null;
                    }
                    if (units[x, y] is Unit unit)
                    {
                        if (unit.OwnerBase != null)
                            unit.OwnerBase.Detach(unit);
                        unit.SetPosition(null, -1, -1);
                        units[x, y] = null;
                    }

                    if (bases[x, y] is Base gameBase)
                    {
                        gameBase.SetPosition(null, -1, -1);
                        bases[x, y] = null;
                    }
                }
            }

            unitCount = 0;
        }
        public IEnumerator<Unit> GetEnumerator()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Unit? unit = units[x, y];

                    if (unit != null)
                    {
                        yield return unit;
                    }
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }



    }
}
