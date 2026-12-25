using System;

namespace Framework.Core.Sound
{
    internal sealed class GroupQuery : IGroupQuery
    {
        private const string Tag = "Group Query";
        
        // === 缓存参数 ===
        private SoundModel Model { get; }

        // === 构造函数 ===
        public GroupQuery(SoundModel model)
        {
            Model = model;
        }
        
        // === 对象查询 ===
        public bool GroupHas(string groupKey)
        {
            var groupKeyIndex = Model.GroupKeyIndex;
            if (!groupKeyIndex.TryGetValue(groupKey, out var groupID)) return false;
            return true;
        }
        
        public SoundGroupRecord GroupGet(string groupKey)
        {
            var groupKeyIndex = Model.GroupKeyIndex;
            if (!groupKeyIndex.TryGetValue(groupKey, out var groupID))
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupKey} does not exist.");
            }
            
            var groupRecords = Model.GroupRecords;
            var groupRecord = groupRecords[groupID];
            if (!groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupKey} is invalid.");
            }
            
            return groupRecord;
        }
        
        public bool GroupTryGet(string groupKey, out SoundGroupRecord groupRecord)
        {
            groupRecord = null;
            var groupKeyIndex = Model.GroupKeyIndex;
            if (!groupKeyIndex.TryGetValue(groupKey, out var groupID)) return false;
            
            var groupRecords = Model.GroupRecords;
            var tmpRecord = groupRecords[groupID];
            if (!tmpRecord.Valid) return false;
            groupRecord = tmpRecord;
            return true;
        }
        
        // === 属性查询 ===
        public float GroupVolumeGet(string groupKey)
        {
            // 音效组存在检测
            var groupKeyIndex = Model.GroupKeyIndex;
            if (!groupKeyIndex.TryGetValue(groupKey, out var groupID))
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupKey} does not exist.");
            }
            
            var groupRecords = Model.GroupRecords;
            var groupRecord = groupRecords[groupID];
            if (!groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]:Group {groupKey} does not exist.");
            }
            
            return groupRecord.Volume;
        }
        
        public bool GroupMuteGet(string groupKey)
        {
            // 音效组存在检测
            var groupKeyIndex = Model.GroupKeyIndex;
            if (!groupKeyIndex.TryGetValue(groupKey, out var groupID))
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupKey} does not exist.");
            }
            
            var groupRecords = Model.GroupRecords;
            var groupRecord = groupRecords[groupID];
            if (!groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]:Group {groupKey} does not exist.");
            }
            return groupRecord.Mute;
        }
        
        public float GroupPitchGet(string groupKey)
        {
            // 音效组存在检测
            var groupKeyIndex = Model.GroupKeyIndex;
            if (!groupKeyIndex.TryGetValue(groupKey, out var groupID))
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupKey} does not exist.");
            }
            
            var groupRecords = Model.GroupRecords;
            var groupRecord = groupRecords[groupID];
            if (!groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]:Group {groupKey} does not exist.");
            }
            
            return groupRecord.Pitch;
        }

    }
}