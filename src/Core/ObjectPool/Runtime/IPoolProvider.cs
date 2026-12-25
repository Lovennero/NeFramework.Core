using System.Threading.Tasks;

namespace Framework.Core.ObjectPool
{
    public interface IPoolProvider
    {
        // === 配置参数 ===
        public string PoolType { get; }

        // === 控制函数 ===
        ValueTask<IPool> PoolAcquire(IPoolSource poolSource);
        void PoolRecycle(IPool pool);
    }
}