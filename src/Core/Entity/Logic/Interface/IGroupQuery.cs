using System.Collections.Generic;

namespace Framework.Core.Entity
{
    public interface IGroupQuery
    {
        // === 查询函数 ===
        bool GroupHas(string groupName);
        EntityGroupRecord GroupGet(string groupName);
        bool GroupTryGet(string groupName, out EntityGroupRecord groupRecord);
    }
}