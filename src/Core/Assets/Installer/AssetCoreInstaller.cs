using Framework.Core.FrameDI;

namespace Framework.Core.Assets
{
    public sealed class AssetCoreInstaller : IInstaller
    {
        public void Install(IBluePrintHandle handle)
        {
            // === 核心数据 ===
            handle.Register<AssetModel>();
            
            // === 依赖逻辑 ===
            handle.Register<AssetChannelControlLogic>().AddBind<IAssetChannelControlLogic>();
            handle.Register<AssetChannelLifeLogic>().AddBind<IAssetChannelLifeLogic>();
            handle.Register<AssetChannelQueryLogic>().AddBind<IAssetChannelQueryLogic>();
            handle.Register<AssetControlLogic>().AddBind<IAssetControlLogic>();
            handle.Register<AssetQueryLogic>().AddBind<IAssetQueryLogic>();
        }
    }
}