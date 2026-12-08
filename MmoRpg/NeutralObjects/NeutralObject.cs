using MmoRpg.Field;
using MmoRpg.Strategies;
using MmoRpg.Terrains;
using MmoRpg.Units;

namespace MmoRpg.NeutralObjects
{
    public abstract class NeutralObject
    {
        private IInteractionStrategy strategy;
        private bool consumed;

        internal TerrainMap? Map { get; set; }
        internal bool CanPlace => Map == null && !consumed;
        protected virtual bool IsSingleUse => false;
        protected virtual bool ConsumeBeforeEffect => false;

        protected NeutralObject(IInteractionStrategy strategy)
        {
            if (strategy == null)
                throw new ArgumentNullException(nameof(strategy));
            this.strategy = strategy;
        }

        protected NeutralObject(NeutralObject other, IInteractionStrategy strategy) : this(strategy)
        {
            consumed = other.consumed;
        }

        protected void SetStrategy(IInteractionStrategy strategy)
        {
            if (strategy == null)
                throw new ArgumentNullException(nameof(strategy));
            this.strategy = strategy;
        }

        public bool Interact(Unit unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));
            GameField? field = unit.Field;
            int x = unit.X;
            int y = unit.Y;
            if (consumed || !unit.IsAlive || field == null || field.GetNeutralObjectAt(x, y) != this)
                return false;

            if (!PrepareInteraction(unit))
                return false;
            if (ConsumeBeforeEffect)
                Consume(field, x, y);

            strategy.Apply(unit);
            OnApplied(unit);
            if (IsSingleUse && !consumed)
                Consume(field, x, y);
            return true;
        }

        private void Consume(GameField field, int x, int y)
        {
            consumed = true;
            field.RemoveNeutralObjectAt(x, y);
        }

        protected virtual bool PrepareInteraction(Unit unit)
        {
            return true;
        }
        protected virtual void OnApplied(Unit unit) { }
        public abstract NeutralObject Clone();
    }
}
