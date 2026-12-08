using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class RemoveUnitCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid unitId;

        public bool? Result { get; private set; }

        public RemoveUnitCommand(GameFacade game, Guid unitId)
        {
            this.game = game;
            this.unitId = unitId;
        }

        public void Execute()
        {
            Result = game.RemoveUnit(unitId);
        }
    }
}
