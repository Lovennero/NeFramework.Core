using Framework.Core.FrameDI;

namespace Framework.Core.UI
{
    public class UICoreInstaller : IInstaller
    {
        public void Install(IBluePrintHandle handle)
        {
            // === 核心数据 ===
            handle.Register<UIModel>();
            handle.Register<UITickModel>();
            
            // === 核心逻辑 ===
            handle.Register<GroupControl>().AddBind<IGroupControl>();
            handle.Register<GroupQuery>().AddBind<IGroupQuery>();
            handle.Register<GroupRegistry>().AddBind<IGroupRegistry>();
            
            handle.Register<RootRegistry>().AddBind<IRootRegistry>();
            
            handle.Register<UIControl>().AddBind<IUIControl>();
            handle.Register<UIQuery>().AddBind<IUIQuery>();
            handle.Register<UIRegistry>().AddBind<IUIRegistry>();
            
            handle.Register<WorldTicker>().AddBind<IWorldTicker>();
        }
    }
}