using System;
using System.Collections.Generic;
using System.Linq;

namespace Framework.Core.Sound
{
    internal sealed class GroupRegistry : IGroupRegistry
    {
        private const string Tag = "Sound Group Lifecycle Logic";

        // === 缓存参数 ===
        private SoundModel Model { get; }

        // === 适配服务 ===
        private ISoundObjectProvider SoundObjectProvider { get; }
        private ISoundClipProvider SoundClipProvider { get; }
        
        // === 构造函数 ===
        public GroupRegistry(SoundModel model, ISoundObjectProvider soundObjectProvider ,ISoundClipProvider soundClipProvider)
        {
            // 缓存参数
            Model = model;
            
            // 辅助服务
            SoundObjectProvider = soundObjectProvider;
            SoundClipProvider = soundClipProvider;
        }

        // === 周期函数 ===
        public SoundGroupRecord GroupAdd(string groupKey, int priority)
        {
            // 组存在检测
            var groupKeyIndex = Model.GroupKeyIndex;
            if (groupKeyIndex.TryGetValue(groupKey, out var groupID))
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupKey} has already exists.");
            }
            
            // 创建音效组缓存
            groupID = Model.GroupID++;
            var groupRecord= new SoundGroupRecord(groupID, groupKey, priority);
            
            // 同步音效组缓存
            groupKeyIndex.Add(groupRecord.GroupKey, groupRecord.GroupID);
            var groupRecords = Model.GroupRecords;
            groupRecords.Add(groupID, groupRecord);
            
            var groupSort = Model.GroupSort;
            groupSort.Add(groupRecord);
            groupSort.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            
            var soundSorts = Model.GroupSoundSorts;
            soundSorts.Add(groupKey, new List<SoundRecord>());

            groupRecord.Valid = true;
            
            // 返回音效组缓存
            return groupRecord;
        }
        
        public void GroupRemove(string groupName)
        {
            // 组存在检测
            var groupKeyIndex = Model.GroupKeyIndex;
            if (!groupKeyIndex.TryGetValue(groupName, out var groupID))
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupName} does not exist.");
            }
            
            var groupRecords = Model.GroupRecords;
            var groupRecord = groupRecords[groupID];
            if (!groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupName} does not exist or is not valid.");
            }
            
            // 设置无效标识
            groupRecord.Valid = false;
            
            // 遍历回收组成员
            var soundRecords = Model.SoundRecords;
            var members = groupRecord.Members.ToArray();
            foreach (var member in members)
            {
                // 默认数据同步
                var soundRecord = soundRecords[member];
                if (soundRecord.Valid)
                {
                    soundRecord.Valid = false;
                    soundRecord.SoundObject.Sound.OnRecycle();

                    // 音效实例回收
                    SoundObjectProvider.Recycle(soundRecord.SoundObject);
                    
                    // 释放资源引用
                    SoundClipProvider.SoundClipRecycle(soundRecord.SoundClip);
                }
                
                // 移除音效缓存
                soundRecords.Remove(member);
                groupRecord.Members.Remove(member);
            }
            
            // 同步音效组缓存
            groupKeyIndex.Remove(groupRecord.GroupKey);
            groupRecords.Remove(groupRecord.GroupID);
            
            var groupSort = Model.GroupSort;
            groupSort.Remove(groupRecord);

            var groupSoundSorts = Model.GroupSoundSorts;
            groupSoundSorts.Remove(groupRecord.GroupKey);
        }
    }
}