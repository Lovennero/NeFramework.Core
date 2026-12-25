namespace Framework.Core.Entity
{
    public interface IWorldTickLogic
    {
        public void Tick(float logicTime, float realTime);
    }
}