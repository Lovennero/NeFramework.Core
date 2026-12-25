using Framework.Core.FrameDI;

namespace Framework.Core.ObjectSingle
{
    public class ObjectSingleCoreInstaller : IInstaller
    {
        public void Install(IBluePrintHandle handle)
        {
            // === 核心数据 ===
            handle.Register<WorldModel>();
            
            // === 依赖逻辑 ===
            handle.Register<ObjectRegistry>().AddBind<IObjectRegistry>();
            handle.Register<ObjectQuery>().AddBind<IObjectQuery>();
        }
    }
}