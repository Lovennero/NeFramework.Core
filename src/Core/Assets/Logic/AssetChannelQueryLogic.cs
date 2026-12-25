
namespace Framework.Core.Assets
{
    internal sealed class AssetChannelQueryLogic : IAssetChannelQueryLogic
    {
        private const string Tag = "Assets Channel Query Logic";
        
        // === 基础数据 ===
        private AssetModel Model { get; }

        // === 构造函数 ===
        public AssetChannelQueryLogic(AssetModel model)
        {
            Model = model;
        }
        
        // === 查询函数 ===
        public bool ChannelHas(string channelName)
        {
            var channelRecords = Model.ChannelRecords;
            return channelRecords.ContainsKey(channelName);
        }
        
        public AssetChannelRecord ChannelGet(string channelName)
        {
            var channelRecords = Model.ChannelRecords;
            return channelRecords[channelName];
        }

        public bool TryGetChannel(string channelName, out AssetChannelRecord channelRecord)
        {
            var channelRecords = Model.ChannelRecords;
            return channelRecords.TryGetValue(channelName, out channelRecord);
        }
    }
}