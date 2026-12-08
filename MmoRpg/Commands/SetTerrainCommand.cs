using MmoRpg.Game;
using MmoRpg.Terrains;

namespace MmoRpg.Commands
{
    public sealed class SetTerrainCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly int x;
        private readonly int y;
        private readonly Terrain terrain;

        public bool? Result { get; private set; }

        public SetTerrainCommand(GameFacade game, int x, int y, Terrain terrain)
        {
            this.game = game;
            this.x = x;
            this.y = y;
            this.terrain = terrain;
        }

        public void Execute()
        {
            Result = game.SetTerrain(x, y, terrain);
        }
    }
}
