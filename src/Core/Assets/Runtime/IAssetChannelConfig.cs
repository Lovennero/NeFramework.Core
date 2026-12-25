namespace Framework.Core.Assets
{
    public interface IAssetChannelConfig
    {
        // === 基本参数 ===
        public string Type { get; }
        public EChannelMode Mode { get; }
    }
}