using MmoRpg.Attributes;
using MmoRpg.Bases;
using MmoRpg.Field;
using MmoRpg.Observers;

namespace MmoRpg.Units
{
    public abstract class Unit : IObservable
    {
        public Guid Id { get; }
        public int X { get; private set; } = -1;
        public int Y { get; private set; } = -1;
        public GameField? Field { get; private set; }
        internal Base? OwnerBase { get; set; }

        private readonly Health health;
        private readonly Armor armor;
        private readonly Attack attack;
        private readonly MagicResistance magicResistance;
        private readonly List<IObserver> observers = new List<IObserver>();
        private readonly HashSet<ResearchType> appliedResearch = new HashSet<ResearchType>();

        public int CurrentHealth => health.Value;
        public int MaxHealth => health.MaxValue;
        public bool IsAlive => !health.IsZero();
        public int ArmorValue => armor.Value;
        public double SpeedMultiplier
        {
            get
            {
                if (Field == null)
                    return 1.0;
                return Field.GetTerrain(X, Y).GetSpeedMultiplier(this);
            }
        }
        public int EffectiveArmor
        {
            get
            {
                if (Field == null)
                    return ArmorValue;

                int bonus = Field.GetTerrain(X, Y).GetArmorBonus(this);
                return (int)Math.Min(int.MaxValue, (long)ArmorValue + bonus);
            }
        }
        public int AttackValue => attack.Value;
        public DamageType AttackType => attack.Type;
        public int MagicResistanceValue => magicResistance.Value;

        protected Unit(Health unitHealth, Armor unitArmor, Attack unitAttack, MagicResistance unitMagicResistance)
        {
            if (unitHealth == null)
                throw new ArgumentNullException(nameof(unitHealth));

            if (unitArmor == null)
                throw new ArgumentNullException(nameof(unitArmor));

            if (unitAttack == null)
                throw new ArgumentNullException(nameof(unitAttack));

            if (unitMagicResistance == null)
                throw new ArgumentNullException(nameof(unitMagicResistance));

            Id = Guid.NewGuid();
            health = new Health(unitHealth);
            armor = new Armor(unitArmor);
            attack = new Attack(unitAttack);
            magicResistance = new MagicResistance(unitMagicResistance);
        }

        protected Unit(Unit other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            Id = other.Id;
            appliedResearch.UnionWith(other.appliedResearch);
            health = new Health(other.health);
            armor = new Armor(other.armor);
            attack = new Attack(other.attack);
            magicResistance = new MagicResistance(other.magicResistance);
        }

        internal void SetPosition(GameField? field, int x, int y)
        {
            Field = field;
            X = x;
            Y = y;
        }

        internal bool CanApplyResearch(ResearchType research)
        {
            if (appliedResearch.Contains(research))
                return true;
            if (research == ResearchType.AttackUpgrade)
                return AttackValue <= int.MaxValue - 10;
            return ArmorValue <= int.MaxValue - 10;
        }

        internal void ApplyResearch(ResearchType research)
        {
            if (appliedResearch.Contains(research))
                return;

            if (research == ResearchType.AttackUpgrade)
                IncreaseAttack(10);
            else
                IncreaseArmor(10);
            appliedResearch.Add(research);
        }

        public bool AttackUnit(Unit target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (!IsAlive || !target.IsAlive || this == target)
                return false;
            if (Field == null || Field != target.Field)
                return false;
            int targetArmor = 0;
            if (AttackType == DamageType.Physical)
                targetArmor = target.EffectiveArmor;
            int damage = attack.CalculateDamage(targetArmor, target.magicResistance);

            target.TakeDamage(damage);
            return true;
        }

        public bool Move(int newX, int newY)
        {
            if (Field == null)
                return false;

            return Field.MoveUnit(this, newX, newY);
        }

        public abstract string GetUnitType();

        public abstract Unit Clone();

        public void Subscribe(IObserver observer)
        {
            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            if (!observers.Contains(observer))
                observers.Add(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            observers.Remove(observer);
        }

        public void Notify(UnitEvent unitEvent)
        {
            if (unitEvent == null)
                throw new ArgumentNullException(nameof(unitEvent));
            if (unitEvent.UnitId != Id)
                throw new ArgumentException("ID события не соответствует ID юнита", nameof(unitEvent));

            Exception? firstError = null;
            foreach (IObserver observer in observers.ToArray())
            {
                try
                {
                    observer.OnUnitEvent(unitEvent);
                }
                catch (Exception error)
                {
                    if (firstError == null)
                        firstError = error;
                }
            }

            if (firstError != null)
                throw new InvalidOperationException("Ошибка наблюдателя. Игровое действие уже выполнено.", firstError);
        }

        public void TakeDamage(int damageValue)
        {
            if (!IsAlive)
                return;

            int previousHealth = CurrentHealth;
            health.Decrease(damageValue);
            int actualDamage = previousHealth - CurrentHealth;
            if (actualDamage == 0)
                return;

            bool died = !IsAlive;
            try
            {
                Notify(new UnitEvent(UnitEventType.Damaged, Id, actualDamage));
            }
            finally
            {
                if (died)
                    FinishDeath();
            }
        }

        private void FinishDeath()
        {
            try
            {
                Notify(new UnitEvent(UnitEventType.Destroyed, Id));
            }
            finally
            {
                try
                {
                    OnDeath();
                }
                finally
                {
                    if (OwnerBase != null)
                        OwnerBase.Detach(this);
                }
            }
        }

        protected virtual void OnDeath()
        {
        }

        public void TakeHeal(int healValue)
        {
            if (IsAlive)
                health.Increase(healValue);
        }

        public void IncreaseArmor(int armorValue)
        {
            armor.Increase(armorValue);
        }

        public void DecreaseArmor(int armorValue)
        {
            armor.Decrease(armorValue);
        }

        protected void ChangeAttackType(DamageType damageType)
        {
            attack.ChangeType(damageType);
        }

        public void IncreaseAttack(int attackValue)
        {
            attack.Increase(attackValue);
        }

        public void DecreaseAttack(int attackValue)
        {
            attack.Decrease(attackValue);
        }

        public void IncreaseMagicResistance(int resistanceValue)
        {
            magicResistance.Increase(resistanceValue);
        }

        public void DecreaseMagicResistance(int resistanceValue)
        {
            magicResistance.Decrease(resistanceValue);
        }
    }
}
