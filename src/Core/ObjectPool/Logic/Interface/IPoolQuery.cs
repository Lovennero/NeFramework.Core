namespace Framework.Core.ObjectPool
{
    public interface IPoolQuery
    {
        bool HasPool(string poolKey);
        PoolRecord GetPool(string poolKey);
        bool TryGetPool(string poolKey, out PoolRecord poolRecord);

        bool ValidGet(int poolID);
    }
}