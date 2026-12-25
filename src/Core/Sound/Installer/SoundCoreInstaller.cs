using Framework.Core.FrameDI;

namespace Framework.Core.Sound
{
    public class SoundCoreInstaller:IInstaller
    {
        public int Order => 6;
        public void Install(IBluePrintHandle handle)
        {
            // === 核心数据 ===
            handle.Register<SoundModel>();
            handle.Register<SoundTickModel>();
            
            // === 核心逻辑 ===
            handle.Register<GroupControl>().AddBind<IGroupControl>();
            handle.Register<GroupQuery>().AddBind<IGroupQuery>();
            handle.Register<GroupRegistry>().AddBind<IGroupRegistry>();
            
            handle.Register<SoundQuery>().AddBind<ISoundQuery>();
            handle.Register<SoundControl>().AddBind<ISoundControl>();
            handle.Register<SoundRegistry>().AddBind<ISoundRegistry>();
            
            handle.Register<WorldTicker>().AddBind<IWorldTicker>();
        }
    }
}