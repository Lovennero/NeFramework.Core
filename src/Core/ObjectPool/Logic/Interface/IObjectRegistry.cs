namespace Framework.Core.ObjectPool
{
    public interface IObjectRegistry
    {
        // === 控制函数 ===
        ObjectRecord ObjectSpawn(int poolID);
        void ObjectUnSpawn(int poolID, int objID);
    }
}