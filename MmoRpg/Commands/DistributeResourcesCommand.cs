using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class DistributeResourcesCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid baseId;
        private readonly Guid buildingId;
        private readonly int amount;

        public bool? Result { get; private set; }

        public DistributeResourcesCommand(GameFacade game, Guid baseId, Guid buildingId, int amount)
        {
            this.game = game;
            this.baseId = baseId;
            this.buildingId = buildingId;
            this.amount = amount;
        }

        public void Execute()
        {
            Result = game.TransferResources(baseId, buildingId, amount);
        }
    }
}
