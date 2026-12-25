using System.Collections.Generic;

namespace Framework.Core.Assets
{
    public interface IAssetQueryLogic
    {
        // === 序号查询 ===
        bool AssetHas(string channelName, int serialID);
        AssetRecord AssetGet(string channelName, int serialID);
        bool AssetTryGet(string channelName, int serialID, out AssetRecord asset);
        
        // === 地址查询 ===
        bool AssetsHas(string channelName, string location);
        void AssetsGetNoAlloc(string channelName, string location, IList<AssetRecord> assets);
    }
}