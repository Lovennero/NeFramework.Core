namespace Framework.Core.ObjectPool
{
    public interface IPool
    { 
        // === 控制函数 ===
        IObject ObjectCreate();
        void ObjectDestroy(IObject @object);
    }
}