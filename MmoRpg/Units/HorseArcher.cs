namespace MmoRpg.Units
{
    public class HorseArcher : Cavalry
    {
        public HorseArcher() : base(40, 15)
        {
        }

        public HorseArcher(HorseArcher other) : base(other)
        {
        }

        public HeavyArcher? Transform()
        {
            if (IsAlive)
            {
                return null;
            }

            return new HeavyArcher();
        }

        protected override void OnDeath()
        {
            if (Field != null && Transform() is HeavyArcher archer)
            {
                Field.ReplaceUnit(this, archer);
            }
        }

        public override string GetUnitType()
        {
            return "HorseArcher";
        }

        public override Unit Clone()
        {
            return new HorseArcher(this);
        }
    }
}


