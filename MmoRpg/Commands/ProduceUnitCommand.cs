using MmoRpg.Game;
using MmoRpg.Factories;

namespace MmoRpg.Commands
{
    public sealed class ProduceUnitCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid barracksId;
        private readonly UnitFactory factory;
        private readonly int x;
        private readonly int y;

        public bool? Result { get; private set; }

        public ProduceUnitCommand(GameFacade game, Guid barracksId, UnitFactory factory, int x, int y)
        {
            this.game = game;
            this.barracksId = barracksId;
            this.factory = factory;
            this.x = x;
            this.y = y;
        }

        public void Execute()
        {
            Result = game.ProduceUnit(barracksId, factory, x, y);
        }
    }
}
