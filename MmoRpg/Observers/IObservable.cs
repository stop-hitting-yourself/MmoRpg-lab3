namespace MmoRpg.Observers
{
    public interface IObservable
    {
        void Subscribe(IObserver observer);
        void Unsubscribe(IObserver observer);
        void Notify(UnitEvent unitEvent);
    }
}
