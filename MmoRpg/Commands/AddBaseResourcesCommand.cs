using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class AddBaseResourcesCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid baseId;
        private readonly int amount;

        public bool? Result { get; private set; }

        public AddBaseResourcesCommand(GameFacade game, Guid baseId, int amount)
        {
            this.game = game;
            this.baseId = baseId;
            this.amount = amount;
        }

        public void Execute()
        {
            Result = game.AddBaseResources(baseId, amount);
        }
    }
}
