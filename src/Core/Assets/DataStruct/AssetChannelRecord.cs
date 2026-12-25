using System.Collections.Generic;

namespace Framework.Core.Assets
{
    public sealed class AssetChannelRecord
    {
        // === 基础参数 ===
        public string ChannelName { get; }
        public string Type { get; }

        // === 核心参数 ===
        public IAssetChannel Channel { get; internal set; }
        
        // === 运行参数 ===
        public bool Valid { get; set; }
        
        // === 成员关系 ===
        internal HashSet<int> Members { get; }
        
        // === 构造函数 ===
        public AssetChannelRecord(string channelName, string type)
        {
            ChannelName = channelName;
            Type = type;
            
            Members = new HashSet<int>();
        }
    }
}