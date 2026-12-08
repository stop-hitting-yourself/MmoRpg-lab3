using MmoRpg.NeutralObjects;

namespace MmoRpg.Terrains
{
    public sealed class TerrainMap
    {
        private readonly Terrain[,] cells;
        private readonly NeutralObject?[,] neutralObjects;

        public TerrainMap(int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));
            if ((long)width * height > Array.MaxLength)
                throw new ArgumentException("Размер карты местности превышает допустимый предел");
            cells = new Terrain[width, height];
            neutralObjects = new NeutralObject?[width, height];
            Terrain plain = new TerrainProxy(new Plain());

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                    cells[x, y] = plain;
            }
        }

        public TerrainMap(TerrainMap other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            cells = (Terrain[,])other.cells.Clone();
            neutralObjects = new NeutralObject?[cells.GetLength(0), cells.GetLength(1)];
            for (int x = 0; x < cells.GetLength(0); x++)
            {
                for (int y = 0; y < cells.GetLength(1); y++)
                {
                    if (other.neutralObjects[x, y] is NeutralObject neutralObject)
                        PlaceNeutralObject(neutralObject.Clone(), x, y);
                }
            }
        }

        public Terrain GetTerrain(int x, int y)
        {
            return cells[x, y];
        }

        public NeutralObject? GetNeutralObjectAt(int x, int y)
        {
            return IsInside(x, y) ? neutralObjects[x, y] : null;
        }

        public bool PlaceNeutralObject(NeutralObject neutralObject, int x, int y)
        {
            if (neutralObject == null)
                throw new ArgumentNullException(nameof(neutralObject));
            if (!IsInside(x, y) || neutralObjects[x, y] != null || !neutralObject.CanPlace)
                return false;

            neutralObjects[x, y] = neutralObject;
            neutralObject.Map = this;
            return true;
        }

        public bool RemoveNeutralObjectAt(int x, int y)
        {
            NeutralObject? neutralObject = GetNeutralObjectAt(x, y);
            if (neutralObject == null)
                return false;

            neutralObjects[x, y] = null;
            neutralObject.Map = null;
            return true;
        }

        private bool IsInside(int x, int y)
        {
            return x >= 0 && x < cells.GetLength(0) && y >= 0 && y < cells.GetLength(1);
        }

        public void SetTerrain(int x, int y, Terrain terrain)
        {
            if (terrain == null)
                throw new ArgumentNullException(nameof(terrain));
            cells[x, y] = terrain is TerrainProxy ? terrain : new TerrainProxy(terrain);
        }
    }
}
