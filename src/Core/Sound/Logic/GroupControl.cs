using System;
using System.Linq;

namespace Framework.Core.Sound
{
    internal sealed class GroupControl : IGroupControl
    {
        private const string Tag = "Sound Group Control Logic";

        // === 内部数据 ===
        private SoundModel Model { get; }

        // === 构造函数 ===
        public GroupControl(SoundModel model)
        {
            Model = model;
        }

        // === 属性控制 ===
        public void GroupVolumeSet(string groupKey, float volume)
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
            
            // 修改音效组对象数据
            groupRecord.Volume = volume;
            
            // 遍历修改音效数据
            var records = Model.SoundRecords;
            var members = groupRecord.Members.ToArray();
            foreach (var member in members)
            {
                var record = records[member];
                var finalVolume = record.Volume * volume;
                record.SoundObject.Sound.Volume = finalVolume;
            }
        }
        
        public void GroupMuteSet(string groupKey, bool mute)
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
            
            // 修改音效组数据
            groupRecord.Mute = mute;
            
            // 遍历修改音效数据
            var records = Model.SoundRecords;
            var members = groupRecord.Members.ToArray();
            foreach (var member in members)
            {
                var record = records[member];
                record.Mute = mute;
                
                var finalMute = record.Mute || mute;
                record.SoundObject.Sound.Mute = finalMute;
            }
        }
        
        public void GroupPitchSet(string groupKey, float pitch)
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
            
            // 修改音效组数据
            groupRecord.Pitch = pitch;
            
            // 遍历修改音效对象
            var records = Model.SoundRecords;
            var members = groupRecord.Members.ToArray();
            foreach (var member in members)
            {
                var record = records[member];
                record.Pitch = pitch;
                
                var finalPitch = pitch * groupRecord.Pitch;
                record.SoundObject.Sound.Pitch = finalPitch;
            }
        }
    }
}