namespace Framework.Core.UI
{
    public interface IGroupQuery
    {
        // === 实体查询 ===
        bool GroupHas(string groupKey);
        GroupRecord GroupGet(string groupKey);
        bool GroupTryGet(string groupKey, out GroupRecord groupRecord);
        
        // === 状态查询 ===
        bool ValidGet(int groupID);
    }
}