using MmoRpg.Bases;
using MmoRpg.Buildings;
using MmoRpg.Factories;
using MmoRpg.Field;
using MmoRpg.Handlers;
using MmoRpg.NeutralObjects;
using MmoRpg.Terrains;
using MmoRpg.Units;

namespace MmoRpg.Game
{
    public sealed class GameFacade
    {
        private readonly GameMediator mediator;
        private readonly Handler handlers;
        private GameField? field;

        internal GameField? StatsSnapshot { get; set; }

        public GameFacade(GameMediator mediator)
        {
            if (mediator == null)
                throw new ArgumentNullException(nameof(mediator));
            this.mediator = mediator;
            handlers = new FieldHandler(this);
            handlers.Then(new UnitHandler(this))
                .Then(new BaseHandler(this))
                .Then(new BuildingHandler(this))
                .Then(new ResourceHandler(this))
                .Then(new ResearchHandler(this))
                .Then(new NeutralObjectHandler(this))
                .Then(new StatsHandler(this));
        }

        public string ProcessInput(string? input)
        {
            return handlers.Handle(input);
        }

        public void CreateField(int width, int height, int unitLimit)
        {
            field = new GameField(width, height, unitLimit);
        }

        public GameField GetFieldState()
        {
            return new GameField(RequireField());
        }

        public void UseField(GameField state)
        {
            field = new GameField(state);
        }

        public void ClearField()
        {
            RequireField().Clear();
        }

        public bool CreateBase(int x, int y, int health, int armor, int resources, int unitLimit)
        {
            return RequireField().PlaceBase(new Base(health, armor, resources, unitLimit), x, y);
        }

        public bool CreateUnit(UnitFactory factory, int x, int y)
        {
            return RequireField().CreateUnit(factory, x, y);
        }

        public bool CreateUnit(Guid baseId, UnitFactory factory, int x, int y)
        {
            return mediator.CreateUnit(RequireField(), baseId, factory, x, y);
        }

        public bool RemoveUnit(Guid unitId)
        {
            GameField current = RequireField();
            Unit? unit = current.GetUnit(unitId);
            return unit != null && current.RemoveUnit(unit);
        }

        public bool MoveUnit(Guid unitId, int x, int y)
        {
            Unit? unit = RequireField().GetUnit(unitId);
            return unit != null && unit.Move(x, y);
        }

        public bool Attack(Guid attackerId, Guid targetId)
        {
            GameField current = RequireField();
            Unit? attacker = current.GetUnit(attackerId);
            Unit? target = current.GetUnit(targetId);
            return attacker != null && target != null && attacker.AttackUnit(target);
        }

        public bool SetShield(Guid unitId, bool raised)
        {
            Unit? unit = RequireField().GetUnit(unitId);
            if (unit == null || !unit.IsAlive || unit is not IShieldBearer shield)
                return false;
            if (shield.ShieldRaised == raised)
                return false;

            if (raised)
                shield.RaiseShield();
            else
                shield.LowerShield();
            return true;
        }

        public bool SwitchDamageType(Guid unitId)
        {
            Unit? unit = RequireField().GetUnit(unitId);
            if (unit == null || !unit.IsAlive || unit is not IDamageTypeSwitcher switcher)
                return false;

            switcher.ChangeDamageType();
            return true;
        }

        public bool HealSelf(Guid unitId)
        {
            Unit? unit = RequireField().GetUnit(unitId);
            if (unit == null || !unit.IsAlive || unit is not ISelfHealable healer)
                return false;
            if (unit.CurrentHealth == unit.MaxHealth)
                return false;

            healer.HealSelf();
            return true;
        }

        public bool AddBaseResources(Guid baseId, int amount)
        {
            Base? owner = mediator.FindBase(RequireField(), baseId);
            if (owner == null)
                return false;

            owner.AddResources(amount);
            return true;
        }

        public IEnumerable<Unit> GetUnits()
        {
            return GetFieldState();
        }

        public IEnumerable<Building> GetBuildings()
        {
            return GetFieldState().GetBuildings();
        }

        public Base? GetBase(Guid baseId)
        {
            return mediator.FindBase(GetFieldState(), baseId);
        }

        public bool SetTerrain(int x, int y, Terrain terrain)
        {
            return RequireField().SetTerrain(x, y, terrain);
        }

        public bool PlaceNeutralObject(NeutralObject neutralObject, int x, int y)
        {
            return RequireField().PlaceNeutralObject(neutralObject, x, y);
        }

        public bool RemoveNeutralObjectAt(int x, int y)
        {
            return RequireField().RemoveNeutralObjectAt(x, y);
        }

        public bool ChangeHealth(Guid unitId, int change)
        {
            Unit? unit = RequireField().GetUnit(unitId);
            if (unit == null || !unit.IsAlive || change == 0)
                return false;
            if (change > 0 && unit.CurrentHealth == unit.MaxHealth)
                return false;

            if (change > 0)
                unit.TakeHeal(change);
            else
                unit.TakeDamage(checked(-change));
            return true;
        }

        public bool ChangeArmor(Guid unitId, int change)
        {
            Unit? unit = RequireField().GetUnit(unitId);
            if (unit == null)
                return false;

            if (change >= 0)
                unit.IncreaseArmor(change);
            else
                unit.DecreaseArmor(checked(-change));
            return true;
        }

        public bool ChangeAttack(Guid unitId, int change)
        {
            Unit? unit = RequireField().GetUnit(unitId);
            if (unit == null)
                return false;

            if (change >= 0)
                unit.IncreaseAttack(change);
            else
                unit.DecreaseAttack(checked(-change));
            return true;
        }

        public bool ChangeMagicResistance(Guid unitId, int change)
        {
            Unit? unit = RequireField().GetUnit(unitId);
            if (unit == null)
                return false;

            if (change >= 0)
                unit.IncreaseMagicResistance(change);
            else
                unit.DecreaseMagicResistance(checked(-change));
            return true;
        }

        public bool Interact(Guid unitId)
        {
            return mediator.Interact(RequireField(), unitId);
        }

        public bool CollectResources(Guid unitId)
        {
            return mediator.CollectResources(RequireField(), unitId);
        }

        public bool BuildBarracks(Guid baseId, int x, int y)
        {
            return mediator.BuildBarracks(RequireField(), baseId, x, y);
        }

        public bool BuildLaboratory(Guid baseId, int x, int y)
        {
            return mediator.BuildLaboratory(RequireField(), baseId, x, y);
        }

        public bool BuildHospital(Guid baseId, int x, int y)
        {
            return mediator.BuildHospital(RequireField(), baseId, x, y);
        }

        public bool TransferResources(Guid baseId, Guid buildingId, int amount)
        {
            return mediator.TransferResources(RequireField(), baseId, buildingId, amount);
        }

        public bool ProduceUnit(Guid buildingId, UnitFactory factory, int x, int y)
        {
            return mediator.ProduceUnit(RequireField(), buildingId, factory, x, y);
        }

        public bool Research(Guid buildingId, ResearchType research)
        {
            return mediator.Research(RequireField(), buildingId, research);
        }

        public bool HealAtHospital(Guid buildingId, Guid unitId)
        {
            return mediator.HealAtHospital(RequireField(), buildingId, unitId);
        }

        private GameField RequireField()
        {
            if (field == null)
                throw new InvalidOperationException("Сначала создайте игровое поле.");
            return field;
        }
    }
}
