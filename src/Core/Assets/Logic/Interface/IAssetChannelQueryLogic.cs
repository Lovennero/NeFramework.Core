namespace Framework.Core.Assets
{
    public interface IAssetChannelQueryLogic
    {
        // === 查询函数 ===
        bool ChannelHas(string channelName);
        AssetChannelRecord ChannelGet(string channelName);
        bool TryGetChannel(string channelName, out AssetChannelRecord channelRecord);
    }
}