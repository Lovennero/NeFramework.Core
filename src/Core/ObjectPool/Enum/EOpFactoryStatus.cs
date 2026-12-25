namespace Framework.Core.ObjectPool
{
    public enum EOpFactoryStatus
    {
        Pend,
        Creating,
        Active,
        Releasing,
        Dead
    }
}