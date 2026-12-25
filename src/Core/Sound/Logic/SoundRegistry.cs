using System;
using System.Threading.Tasks;

namespace Framework.Core.Sound
{
    internal sealed class SoundRegistry : ISoundRegistry
    {
        private const string Tag = "Sound Lifecycle Logic";

        // === 缓存参数 ===
        private SoundModel Model { get; }

        // === 辅助服务 ===
        private ISoundObjectProvider ObjectProvider { get; }
        private ISoundClipProvider SoundClipProvider { get; }
        
        // === 构造函数 ===
        public SoundRegistry(SoundModel model, ISoundObjectProvider objectProvider, ISoundClipProvider soundClipProvider)
        {
            // 缓存参数
            Model = model;
            
            // 辅助服务
            ObjectProvider = objectProvider;
            SoundClipProvider = soundClipProvider;
        }

        // === 控制函数 ===
        public async ValueTask<SoundRecord> SoundAcquire(int groupID, string soundName, ISoundClipSource clipSource, ISoundObjectSource objectSource, int priority = 0)
        {
            // 获取音效组
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord))
            {
                throw new InvalidOperationException($"[{Tag}]: Group {groupID} does not exist.");
            }
            
            // 创建音效数据
            var entityID = Model.SoundID++;

            // 同步音效缓存
            var soundRecord = new SoundRecord(entityID, soundName, groupRecord.GroupID, groupRecord.GroupKey, objectSource, priority);
            
            var records = Model.SoundRecords;
            records.Add(soundRecord.ID, soundRecord);
            groupRecord.Members.Add(soundRecord.ID);
            
            var soundSort = Model.GroupSoundSorts[soundRecord.GroupKey];
            soundSort.Add(soundRecord);
            soundSort.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            
            // 加载音效资源
            var clip = await SoundClipProvider.SoundClipAcquire(clipSource);
            soundRecord.SoundClip = clip;
            
            // 获取音效预制体
            var soundObject = await ObjectProvider.SoundAcquire(soundName, objectSource);
            soundRecord.SoundObject = soundObject;
            
            // 执行音效周期
            var mute = soundRecord.Mute || groupRecord.Mute;
            var volume = soundRecord.Volume * groupRecord.Volume;
            var pitch = soundRecord.Pitch * groupRecord.Pitch;
            soundRecord.SoundObject.Sound.OnAcquire(clip, mute, volume, pitch);
            
            // 配置对象参数
            soundRecord.Valid = true;

            // 返回音效记录
            return soundRecord;
        }
        public void Recycle(int groupID, int soundID)
        {
            // 查询对象换粗
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord))
            {
                throw new InvalidOperationException($"[{Tag}]: Group {groupID} does not exist.");
            }
            
            var soundRecords = Model.SoundRecords;
            if (!soundRecords.TryGetValue(soundID, out var soundRecord) || !soundRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The sound record {soundID} does not exist.");
            }

            if (!groupRecord.Members.Contains(soundRecord.ID))
            {
                throw new InvalidOperationException($"[{Tag}]: The sound {soundRecord.Name} is not a member of group {groupRecord.GroupKey}");
            }
            
            soundRecord.Valid = false;
            soundRecord.SoundObject.Sound.OnRecycle();
            
            // 回收对象实例
            ObjectProvider.Recycle(soundRecord.SoundObject);
            
            // 释放资源引用
            SoundClipProvider.SoundClipRecycle(soundRecord.SoundClip);
            
            // 同步对象缓存
            soundRecords.Remove(soundRecord.ID);
            groupRecord.Members.Remove(soundRecord.ID);
            var groupSoundSorts = Model.GroupSoundSorts;
            groupSoundSorts[soundRecord.GroupKey].Remove(soundRecord);
        }
    }
}