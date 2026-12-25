namespace Framework.Core.Assets
{
    public sealed class AssetRecord
    {
         // === 基本参数 ===
         public int SerialID { get; }
         public string Location { get; }
         public string ChannelKey { get; }
         
         // === 核心参数 ===
         public IAsset Asset { get; }
         
         // === 逻辑参数 ===
         public bool Valid { get; set; }

         // === 构造函数 ===
         public AssetRecord(int serialID, string location, string channelKey, IAsset asset)
         {
             // 基本参数
             SerialID = serialID;
             Location = location;
             ChannelKey = channelKey;
             
             // 核心参数
             Asset = asset;
         }
    }
}