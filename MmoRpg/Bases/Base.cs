using MmoRpg.Attributes;
using MmoRpg.Buildings;
using MmoRpg.Factories;
using MmoRpg.Field;
using MmoRpg.Observers;
using MmoRpg.Units;

namespace MmoRpg.Bases
{
    public sealed class Base : IObserver
    {
        private const int UnitCost = 50;
        private readonly Health health;
        private readonly Armor armor;
        private readonly List<Unit> units = new List<Unit>();
        private readonly List<UnitEvent> eventLog = new List<UnitEvent>();
        private readonly HashSet<ResearchType> completedResearch = new HashSet<ResearchType>();

        public Guid Id { get; }
        public int X { get; private set; } = -1;
        public int Y { get; private set; } = -1;
        public GameField? Field { get; private set; }
        public int CurrentHealth => health.Value;
        public int MaxHealth => health.MaxValue;
        public bool IsAlive => !health.IsZero();
        public int ArmorValue => armor.Value;
        public int Resources { get; private set; }
        public int UnitLimit { get; }
        public int UnitCount => units.Count;
        public IReadOnlyList<UnitEvent> EventLog => eventLog.AsReadOnly();

        public Base(int healthValue, int armorValue, int resources, int unitLimit)
        {
            if (resources < 0)
                throw new ArgumentOutOfRangeException(nameof(resources));
            if (unitLimit < 0)
                throw new ArgumentOutOfRangeException(nameof(unitLimit));
            Id = Guid.NewGuid();
            health = new Health(healthValue);
            armor = new Armor(armorValue);
            Resources = resources;
            UnitLimit = unitLimit;
        }

        internal Base(Base other)
        {
            Id = other.Id;
            health = new Health(other.health);
            armor = new Armor(other.armor);
            Resources = other.Resources;
            UnitLimit = other.UnitLimit;
            eventLog.AddRange(other.eventLog);
            completedResearch.UnionWith(other.completedResearch);
        }

        internal void SetPosition(GameField? field, int x, int y)
        {
            Field = field;
            X = x;
            Y = y;
        }

        public void TakeDamage(int damageValue)
        {
            health.Decrease(armor.ReduceDamage(damageValue));
        }

        public void AddResources(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));
            Resources = checked(Resources + amount);
        }

        public bool Build(Building building, int x, int y)
        {
            if (building == null)
                throw new ArgumentNullException(nameof(building));

            int cost = building.ConstructionCost;
            if (!IsAlive || Field == null || building.OwnerBase != this)
                return false;
            if (cost < 0 || Resources < cost || !Field.PlaceBuilding(building, x, y))
                return false;

            Resources -= cost;
            return true;
        }

        public bool TransferResources(Building building, int amount)
        {
            if (building == null)
                throw new ArgumentNullException(nameof(building));

            if (!IsAlive || Field == null || building.Field != Field || building.OwnerBase != this ||
                amount <= 0 || amount > Resources || amount > int.MaxValue - building.Resources)
                return false;

            building.AddResources(amount);
            Resources -= amount;
            return true;
        }

        public bool HasResearch(ResearchType research)
        {
            return completedResearch.Contains(research);
        }

        internal bool CompleteResearch(Laboratory laboratory, ResearchType research)
        {
            if (!Enum.IsDefined(research) || HasResearch(research) || !laboratory.CanOperate(Laboratory.ResearchCost))
                return false;

            foreach (Unit unit in units)
            {
                if (unit.IsAlive && !unit.CanApplyResearch(research))
                    return false;
            }

            laboratory.SpendResources(Laboratory.ResearchCost);
            foreach (Unit unit in units)
            {
                if (unit.IsAlive)
                    unit.ApplyResearch(research);
            }
            completedResearch.Add(research);
            return true;
        }

        internal bool CanApplyResearch(Unit unit)
        {
            foreach (ResearchType research in completedResearch)
            {
                if (!unit.CanApplyResearch(research))
                    return false;
            }
            return true;
        }

        internal void ApplyResearch(Unit unit)
        {
            foreach (ResearchType research in completedResearch)
                unit.ApplyResearch(research);
        }

        public bool CreateUnit(UnitFactory factory, int x, int y)
        {
            return CreateUnit(factory, x, y, null);
        }

        internal bool CreateUnit(UnitFactory factory, int x, int y, Barracks? barracks)
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));
            GameField? field = Field;
            if (field == null || !field.CanPlaceUnitAt(x, y))
                return false;
            if (!CanCreateUnit(field) || !CanPayForUnit(barracks, x, y))
                return false;

            Unit unit = factory.CreateUnit();
            if (Field != field || !CanCreateUnit(field) || !CanPayForUnit(barracks, x, y))
                return false;
            if (!unit.IsAlive || !CanApplyResearch(unit) || !field.PlaceUnit(unit, x, y))
                return false;

            ApplyResearch(unit);
            Register(unit);
            if (barracks == null)
                Resources -= UnitCost;
            else
                barracks.SpendResources(Barracks.UnitCost);
            unit.Notify(new UnitEvent(UnitEventType.Created, unit.Id));
            return true;
        }

        private bool CanPayForUnit(Barracks? barracks, int x, int y)
        {
            if (barracks == null)
                return Resources >= UnitCost;
            return barracks.CanProduceAt(x, y);
        }

        private bool CanCreateUnit(GameField field)
        {
            if (!IsAlive || UnitCount >= UnitLimit)
                return false;

            int attachedUnits = 0;
            foreach (Unit unit in field)
            {
                if (unit.OwnerBase == this)
                    attachedUnits++;
            }
            return attachedUnits < UnitLimit;
        }

        internal void Register(Unit unit)
        {
            unit.OwnerBase = this;
            units.Add(unit);
            unit.Subscribe(this);
        }

        internal void Detach(Unit unit)
        {
            if (unit.OwnerBase != this)
                return;

            int index = FindUnitIndex(unit.Id);
            if (index >= 0)
                units.RemoveAt(index);
            unit.Unsubscribe(this);
            unit.OwnerBase = null;
        }

        public void OnUnitEvent(UnitEvent unitEvent)
        {
            if (unitEvent == null)
                throw new ArgumentNullException(nameof(unitEvent));
            int index = FindUnitIndex(unitEvent.UnitId);
            if (index < 0)
                return;

            if (unitEvent.Type == UnitEventType.Destroyed)
            {
                Unit unit = units[index];
                if (unit.IsAlive)
                    return;

                units.RemoveAt(index);
                unit.Unsubscribe(this);
            }
            eventLog.Add(unitEvent);
        }

        private int FindUnitIndex(Guid id)
        {
            for (int i = 0; i < units.Count; i++)
            {
                if (units[i].Id == id)
                    return i;
            }
            return -1;
        }
    }
}
