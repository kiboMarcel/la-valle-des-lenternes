namespace Valley.Application
{
    public interface ICounter
    {
        int Value { get; }
        void Increment();
    }
}
