using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class RemoveNeutralObjectCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly int x;
        private readonly int y;

        public bool? Result { get; private set; }

        public RemoveNeutralObjectCommand(GameFacade game, int x, int y)
        {
            this.game = game;
            this.x = x;
            this.y = y;
        }

        public void Execute()
        {
            Result = game.RemoveNeutralObjectAt(x, y);
        }
    }
}
