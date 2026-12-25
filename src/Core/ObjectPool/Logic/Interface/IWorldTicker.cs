namespace Framework.Core.ObjectPool
{
    public interface IWorldTicker
    {
        void Tick(float logicTime, float realTime);
    }
}