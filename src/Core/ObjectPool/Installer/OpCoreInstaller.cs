using Framework.Core.FrameDI;

namespace Framework.Core.ObjectPool
{
    public class OpCoreInstaller : IInstaller
    {
        public void Install(IBluePrintHandle handle)
        {
            // === 运行数据 ===
            handle.Register<WorldModel>();
            handle.Register<WorldTickModel>();
            
            // === 运行逻辑 ===
            handle.Register<PoolRegistry>().AddBind<IPoolRegistry>();
            handle.Register<ObjectQuery>().AddBind<IObjectQuery>();
            handle.Register<ObjectRegistry>().AddBind<IObjectRegistry>();
            handle.Register<PoolQuery>().AddBind<IPoolQuery>();
            handle.Register<WorldTicker>().AddBind<IWorldTicker>();
        }
    }
}