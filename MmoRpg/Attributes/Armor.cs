namespace MmoRpg.Attributes
{
    public class Armor
    {
        public int Value { get; private set; }

        public Armor(int armorValue)
        {
            if (armorValue < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(armorValue), "Начальное значение брони не может быть отрицательным");
            }

            Value = armorValue;
        }

        public Armor(Armor other)
        {
            if (other == null)
            {
                throw new ArgumentNullException("other", "Нельзя скопировать броню из объекта со значением null");
            }

            Value = other.Value;
        }

        public void Decrease(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Величина уменьшения брони не может быть отрицательной");
            }

            Value = Math.Max(0, Value - amount);
        }

        public void Increase(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Величина увеличения брони не может быть отрицательной");
            }

            Value = checked(Value + amount);
        }

        public int ReduceDamage(int damage)
        {
            return ReduceDamage(damage, Value);
        }

        internal static int ReduceDamage(int damage, int armorValue)
        {
            if (damage < 0)
            {
                throw new ArgumentException("Урон не может быть отрицательным");
            }

            double coefficient = 1.0 - (0.06 * armorValue) / (1.0 + 0.06 * armorValue);

            return (int)Math.Round(damage * coefficient);
        }
    }
}
