using System;

namespace Framework.Core.Entity
{
    internal sealed class GroupQuery : IGroupQuery
    {
        private const string Tag = "Group Query";
        
        // === 缓存参数 ===
        private EntityModel Model { get; }

        // === 构造函数 ===
        public GroupQuery(EntityModel model)
        {
            Model = model;
        }
        
        // === 查询函数 ===
        public bool GroupHas(string groupName)
        {
            var groupNameIndex = Model.GroupKeyIndex;
            if (!groupNameIndex.TryGetValue(groupName, out var groupID)) return false;
            return true;
        }
        public EntityGroupRecord GroupGet(string groupName)
        {
            var groupNameIndex = Model.GroupKeyIndex;
            if (!groupNameIndex.TryGetValue(groupName, out var groupID))
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupName} does not exist.");
            }
            
            var groupRecords = Model.GroupRecords;
            var groupRecord = groupRecords[groupID];
            if (!groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupName} is invalid.");
            }
            
            return groupRecord;
        }
        
        public bool GroupTryGet(string groupName, out EntityGroupRecord groupRecord)
        {
            groupRecord = null;
            var groupNameIndex = Model.GroupKeyIndex;
            if (!groupNameIndex.TryGetValue(groupName, out var groupID)) return false;
            
            var groupRecords = Model.GroupRecords;
            groupRecord = groupRecords[groupID];
            return true;
        }
    }
}