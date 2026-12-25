
using System.Threading.Tasks;

namespace Framework.Core.ObjectPool
{
    public interface IPoolRegistry
    {
        // === 周期函数 ===
        ValueTask<PoolRecord> PoolCreate(string poolKey, IPoolSource poolSource, PoolParams poolParams);
        void PoolRelease(int poolID);
    }
}