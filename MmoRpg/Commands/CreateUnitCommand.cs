using MmoRpg.Game;
using MmoRpg.Factories;

namespace MmoRpg.Commands
{
    public sealed class CreateUnitCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly UnitFactory factory;
        private readonly int x;
        private readonly int y;
        private readonly Guid? baseId;

        public bool? Result { get; private set; }

        public CreateUnitCommand(GameFacade game, UnitFactory factory, int x, int y, Guid? baseId)
        {
            this.game = game;
            this.factory = factory;
            this.x = x;
            this.y = y;
            this.baseId = baseId;
        }

        public CreateUnitCommand(GameFacade game, UnitFactory factory, int x, int y)
            : this(game, factory, x, y, null)
        {
        }

        public void Execute()
        {
            if (baseId.HasValue)
                Result = game.CreateUnit(baseId.Value, factory, x, y);
            else
                Result = game.CreateUnit(factory, x, y);
        }
    }
}
