using System;

namespace Framework.Core.UI
{
    internal sealed class GroupQuery : IGroupQuery
    {
        private const string Tag = "Group Query";

        // === 缓存参数 ===
        private UIModel Model { get; }
        
        // === 构造函数 ===
        public GroupQuery(UIModel model)
        {
            Model = model;
        }
        
        // === 实体查询 ===
        public bool GroupHas(string groupKey)
        {
            var groupKeyIndex = Model.GroupKeyIndex;
            if (!groupKeyIndex.ContainsKey(groupKey)) return false;
            return true;
        }
        
        public GroupRecord GroupGet(string groupKey)
        {
            var groupKeyIndex = Model.GroupKeyIndex;
            if (!groupKeyIndex.TryGetValue(groupKey, out var groupID))
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupKey} does not exist.");
            }

            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group record {groupID} is invalid.");
            }

            return groupRecord;
        }
        
        public bool GroupTryGet(string groupKey, out GroupRecord groupRecord)
        {
            groupRecord = null;
            var groupKeyIndex = Model.GroupKeyIndex;
            if (!groupKeyIndex.TryGetValue(groupKey, out var groupID)) return false;
            
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var tmpGroupRecord) || !tmpGroupRecord.Valid) return false;
            
            groupRecord = tmpGroupRecord;
            return true;
        }
        
        // === 状态查询 ===
        public bool ValidGet(int groupID)
        {
            var groups =  Model.GroupRecords;
            if (!groups.TryGetValue(groupID, out var groupRecord)) return false;
            return groupRecord.Valid;
        }
    }
}