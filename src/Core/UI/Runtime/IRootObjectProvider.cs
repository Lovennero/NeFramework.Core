namespace Framework.Core.UI
{
    public interface IRootObjectProvider
    { 
        // === 控制函数 ===
        IRootObject RootAcquire();
        void RootRecycle(IRootObject rootObject);
    }
}