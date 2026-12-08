using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class ClearFieldCommand : ICommand
    {
        private readonly GameFacade game;


        public ClearFieldCommand(GameFacade game)
        {
            this.game = game;
        }

        public void Execute()
        {
            game.ClearField();
        }
    }
}
