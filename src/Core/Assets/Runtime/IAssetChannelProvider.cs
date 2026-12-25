using System.Threading.Tasks;

namespace Framework.Core.Assets
{
    public interface IAssetChannelProvider
    { 
        // === 基本参数 ===
        public string Type { get; }

        // === 周期函数 ===
        ValueTask<IAssetChannel> ChannelInitialize(string channelName, IAssetChannelConfig channelConfig); 
        ValueTask ChannelRelease(IAssetChannel channel);
    }
}