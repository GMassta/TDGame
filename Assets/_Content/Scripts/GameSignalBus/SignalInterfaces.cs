namespace _Content.Scripts.GameSignalBus
{
    public interface ISignal
    {
        
    }

    public interface ISignalHandler<TSignal> where TSignal : ISignal
    {
        void onSignal(TSignal signal);
    }
}