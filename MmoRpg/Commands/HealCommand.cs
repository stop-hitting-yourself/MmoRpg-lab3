using MmoRpg.Game;

namespace MmoRpg.Commands
{
    public sealed class HealCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid hospitalId;
        private readonly Guid unitId;

        public bool? Result { get; private set; }

        public HealCommand(GameFacade game, Guid hospitalId, Guid unitId)
        {
            this.game = game;
            this.hospitalId = hospitalId;
            this.unitId = unitId;
        }

        public void Execute()
        {
            Result = game.HealAtHospital(hospitalId, unitId);
        }
    }
}
