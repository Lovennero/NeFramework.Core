using Framework.Core.FrameDI;

namespace Framework.Core.Entity
{
    public class EntityCoreInstaller : IInstaller
    {
        public void Install(IBluePrintHandle handle)
        {
            // === 核心数据 ===
            handle.Register<EntityModel>();
            handle.Register<EntityTickModel>();
            
            // === 核心逻辑 ===
            handle.Register<EntityControl>().AddBind<IEntityControl>();
            handle.Register<EntityQuery>().AddBind<IEntityQuery>();
            handle.Register<EntityRegistry>().AddBind<IEntityRegistry>();

            handle.Register<GroupQuery>().AddBind<IGroupQuery>();
            handle.Register<GroupRegistry>().AddBind<IGroupRegistry>();
            handle.Register<WorldTickLogic>().AddBind<IWorldTickLogic>();
        }
    }
}