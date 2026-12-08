using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class InteractCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid unitId;

        public bool? Result { get; private set; }

        public InteractCommand(GameFacade game, Guid unitId)
        {
            this.game = game;
            this.unitId = unitId;
        }

        public void Execute()
        {
            Result = game.Interact(unitId);
        }
    }
}
