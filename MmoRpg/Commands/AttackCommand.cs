using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class AttackCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid attackerId;
        private readonly Guid targetId;

        public bool? Result { get; private set; }

        public AttackCommand(GameFacade game, Guid attackerId, Guid targetId)
        {
            this.game = game;
            this.attackerId = attackerId;
            this.targetId = targetId;
        }

        public void Execute()
        {
            Result = game.Attack(attackerId, targetId);
        }
    }
}
