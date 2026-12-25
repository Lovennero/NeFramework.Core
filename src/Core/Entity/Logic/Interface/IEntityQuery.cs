using System.Collections.Generic;

namespace Framework.Core.Entity
{
    public interface IEntityQuery
    {
        // === 查询函数 ===
        bool EntityHas(int entityID);
        bool EntityHas(int groupID, int id);

        EntityRecord EntityGet(int entityID);
        EntityRecord EntityGet(int groupID, int id);

        bool EntityTryGet(int entityID, out EntityRecord record);
        bool EntityTryGet(int groupID, int entityID, out EntityRecord record);
        
        List<EntityRecord> GroupEntitiesGet(int groupID);
        
        ELifePhase LifePhaseGet(int entityID);
        EShowPhase ShowPhaseGet(int entityID);
        
        // === 逃逸函数 ===
        IEntityObject GetEntity(int entityID);
    }
}