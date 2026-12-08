using MmoRpg.Attributes;

namespace MmoRpg.Units
{
    public class LightArcher : Archer, IDamageTypeSwitcher
    {
        private int attackPenalty;

        public LightArcher()
            : base(5, 30, DamageType.Physical)
        {
        }

        public LightArcher(LightArcher other)
            : base(other)
        {
            attackPenalty = other.attackPenalty;
        }

        public void ChangeDamageType()
        {
            if (!IsAlive)
            {
                return;
            }

            if (AttackType == DamageType.Physical)
            {
                attackPenalty = Math.Min(10, AttackValue);
                DecreaseAttack(attackPenalty);
                ChangeAttackType(DamageType.Magical);
            }
            else
            {
                IncreaseAttack(attackPenalty);
                ChangeAttackType(DamageType.Physical);
                attackPenalty = 0;
            }
        }

        public override string GetUnitType()
        {
            return "LightArcher";
        }

        public override Unit Clone()
        {
            return new LightArcher(this);
        }
    }
}

