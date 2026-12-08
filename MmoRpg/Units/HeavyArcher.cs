using MmoRpg.Attributes;

namespace MmoRpg.Units
{
    public class HeavyArcher : Archer, IDamageTypeSwitcher, ISelfHealable
    {
        public HeavyArcher()
            : base(20, 40, DamageType.Physical)
        {
        }

        public HeavyArcher(HeavyArcher other)
            : base(other)
        {
        }

        public void ChangeDamageType()
        {
            if (!IsAlive)
            {
                return;
            }

            if (AttackType == DamageType.Physical)
            {
                ChangeAttackType(DamageType.Magical);
            }
            else
            {
                ChangeAttackType(DamageType.Physical);
            }
        }

        public void HealSelf()
        {
            if (!IsAlive)
            {
                return;
            }

            TakeHeal(50);
        }

        public override string GetUnitType()
        {
            return "HeavyArcher";
        }

        public override Unit Clone()
        {
            return new HeavyArcher(this);
        }
    }
}

