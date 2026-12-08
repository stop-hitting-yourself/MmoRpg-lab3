using MmoRpg.Game;
using MmoRpg.NeutralObjects;

namespace MmoRpg.Commands
{
    public sealed class PlaceNeutralObjectCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly NeutralObject neutralObject;
        private readonly int x;
        private readonly int y;

        public bool? Result { get; private set; }

        public PlaceNeutralObjectCommand(GameFacade game, NeutralObject neutralObject, int x, int y)
        {
            this.game = game;
            this.neutralObject = neutralObject;
            this.x = x;
            this.y = y;
        }

        public void Execute()
        {
            Result = game.PlaceNeutralObject(neutralObject, x, y);
        }
    }
}
