using System;

namespace Framework.Core.Assets
{
    public interface IAssetChannelControlLogic
    {
        AssetRecord AssetLoad(string channelKey, string location, Type assetType);
        void AssetRelease(string channelName, int serialID);
    }
}