namespace MmoRpg.Units
{
    public interface IShieldBearer
    {
        bool ShieldRaised { get; }
        void RaiseShield();
        void LowerShield();
    }
}
