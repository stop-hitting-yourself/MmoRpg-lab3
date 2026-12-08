namespace MmoRpg.Observers
{
    public interface IObserver
    {
        void OnUnitEvent(UnitEvent unitEvent);
    }
}
