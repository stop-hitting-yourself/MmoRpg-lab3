using MmoRpg.Game;
using MmoRpg.Field;

namespace MmoRpg.Commands
{
    public sealed class UseFieldCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly GameField state;

        public UseFieldCommand(GameFacade game, GameField state)
        {
            this.game = game;
            this.state = state;
        }

        public void Execute()
        {
            game.UseField(state);
        }
    }
}
