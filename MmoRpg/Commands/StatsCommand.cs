using MmoRpg.Game;
using MmoRpg.Field;

namespace MmoRpg.Commands
{
    public sealed class StatsCommand : ICommand
    {
        private readonly GameFacade game;


        public GameField? Result { get; private set; }

        public StatsCommand(GameFacade game)
        {
            this.game = game;
        }

        public void Execute()
        {
            Result = game.GetFieldState();
        }
    }
}
