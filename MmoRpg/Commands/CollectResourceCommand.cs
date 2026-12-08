using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class CollectResourceCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid unitId;

        public bool? Result { get; private set; }

        public CollectResourceCommand(GameFacade game, Guid unitId)
        {
            this.game = game;
            this.unitId = unitId;
        }

        public void Execute()
        {
            Result = game.CollectResources(unitId);
        }
    }
}
