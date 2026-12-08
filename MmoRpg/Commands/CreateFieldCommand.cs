using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class CreateFieldCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly int width;
        private readonly int height;
        private readonly int unitLimit;

        public CreateFieldCommand(GameFacade game, int width, int height, int unitLimit)
        {
            this.game = game;
            this.width = width;
            this.height = height;
            this.unitLimit = unitLimit;
        }

        public void Execute()
        {
            game.CreateField(width, height, unitLimit);
        }
    }
}
