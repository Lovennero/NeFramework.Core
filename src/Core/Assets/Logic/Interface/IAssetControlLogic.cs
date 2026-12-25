using System.Collections;
using System.Threading.Tasks;

namespace Framework.Core.Assets
{
    public interface IAssetControlLogic
    { 
        // === 查询函数 ===
        object AssetObjectGet(int serialID);
        float ProgressGet(int serialID);
        public bool IsDoneGet(int serialID);
        
        // === 异步函数 ===
        ValueTask WaitForLifeAsync(int assetID);
        IEnumerator WaitForLifeCoro(int assetID);
        
        // === 框架后门 ===
        IAsset RawAssetGet(int serialID);
    }
}