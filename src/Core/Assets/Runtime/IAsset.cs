using System.Collections;
using System.Threading.Tasks;

namespace Framework.Core.Assets
{
    public interface IAsset
    {
        // === 公开参数 ===
        object Asset { get; }
        float Progress { get; }
        public bool IsDone { get; }
        
        // === 释放函数 ===
        void AssetRelease();
        
        // === 异步统一 ===
        public ValueTask WaitForLifeAsync();
        
        public IEnumerator WaitForLifeCoro();
    }
}