using MmoRpg.Units;

namespace MmoRpg.Strategies
{
    public interface IInteractionStrategy
    {
        void Apply(Unit unit);
    }
}
