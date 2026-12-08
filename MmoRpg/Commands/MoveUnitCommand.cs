using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class MoveUnitCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid unitId;
        private readonly int x;
        private readonly int y;

        public bool? Result { get; private set; }

        public MoveUnitCommand(GameFacade game, Guid unitId, int x, int y)
        {
            this.game = game;
            this.unitId = unitId;
            this.x = x;
            this.y = y;
        }

        public void Execute()
        {
            Result = game.MoveUnit(unitId, x, y);
        }
    }
}
