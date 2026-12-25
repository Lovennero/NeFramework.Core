namespace Framework.Core.UI
{
    public interface IWorldTicker
    {
        void Tick(float logicTime, float realTime);
    }
}