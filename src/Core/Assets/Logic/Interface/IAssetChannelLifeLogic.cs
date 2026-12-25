using System.Threading.Tasks;

namespace Framework.Core.Assets
{
    public interface IAssetChannelLifeLogic
    {
        // === 周期函数 ===
        ValueTask<AssetChannelRecord> ChannelAdd(string channelName, IAssetChannelConfig channelConfig);
        ValueTask ChannelRemove(string channelName);
    }
}