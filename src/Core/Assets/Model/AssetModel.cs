using System.Collections.Generic;

namespace Framework.Core.Assets
{
    internal sealed class AssetModel
    {
        // === 映射数据 ===
        public readonly Dictionary<string, AssetChannelRecord> ChannelRecords = new();
        public readonly Dictionary<int, AssetRecord> Records = new();
        
        // === 逻辑数据 ===
        public int SerialID = 0;
    }
}