using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class CreateBaseCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly int x;
        private readonly int y;
        private readonly int health;
        private readonly int armor;
        private readonly int resources;
        private readonly int unitLimit;

        public bool? Result { get; private set; }

        public CreateBaseCommand(GameFacade game, int x, int y, int health, int armor, int resources, int unitLimit)
        {
            this.game = game;
            this.x = x;
            this.y = y;
            this.health = health;
            this.armor = armor;
            this.resources = resources;
            this.unitLimit = unitLimit;
        }

        public void Execute()
        {
            Result = game.CreateBase(x, y, health, armor, resources, unitLimit);
        }
    }
}
