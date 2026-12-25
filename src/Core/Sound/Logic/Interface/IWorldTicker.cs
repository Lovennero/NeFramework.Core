namespace Framework.Core.Sound
{
    public interface IWorldTicker
    {
        void Tick(float logicTime, float realTime);
    }
}