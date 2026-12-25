using System;

namespace Framework.Core.Assets
{
    public interface IAssetChannel
    {
        // === 控制函数 ===
        IAsset AssetLoad(string location, Type assetType);
        void AssetRelease(IAsset asset);
    }
}