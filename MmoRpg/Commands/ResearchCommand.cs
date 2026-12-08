using MmoRpg.Game;
using MmoRpg.Bases;

namespace MmoRpg.Commands
{
    public sealed class ResearchCommand : ICommand
    {
        private readonly GameFacade game;
        private readonly Guid laboratoryId;
        private readonly ResearchType research;

        public bool? Result { get; private set; }

        public ResearchCommand(GameFacade game, Guid laboratoryId, ResearchType research)
        {
            this.game = game;
            this.laboratoryId = laboratoryId;
            this.research = research;
        }

        public void Execute()
        {
            Result = game.Research(laboratoryId, research);
        }
    }
}
