
using System;
using System.Collections.Generic;
using System.Linq;

namespace Framework.Core.Sound
{
    internal sealed class SoundQuery : ISoundQuery
    {
        private const string Tag = "Sound General Query Logic";
        
        // === 缓存参数 ===
        private SoundModel Model { get; }

        // === 构造函数 ===
        public SoundQuery(SoundModel model)
        {
            Model = model;
        }
        
        // === 查询函数 ===
        public bool SoundHas(int id)
        {
            var records = Model.SoundRecords;
            return records.TryGetValue(id, out var record) && record.Valid;
        }
        
        public SoundRecord SoundGet(int id)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The Sound {id} does not exist or is invalid.");
            } 
            return record;
        }
        
        public bool SoundTryGet(int id, out SoundRecord record)
        {
            record = null;
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord) || !soundRecord.Valid) return false;
            record = soundRecord;
            return true;
        }
        
        public List<SoundRecord> RecordsGet(int groupID)
        {
            // 音效组存在检测
            var groups = Model.GroupRecords;
            if (!groups.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: Group {groupID} Members infos does not exist.");
            }

            // 遍历查询对象
            var records = Model.SoundRecords;
            var members = groupRecord.Members.ToArray();
            var list = new List<SoundRecord>(groupRecord.Members.Count);
            
            foreach (var member in members)
            {
                if(!records.TryGetValue(member, out var record) || !record.Valid) continue;
                list.Add(record);
            }
            list.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            
            // 返回记录列表
            return list;
        }
        
        // === 属性查询 ===
        public float GetVolume(int id)
        {
            // 查询音效对象
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord))
            {
                throw new InvalidOperationException($"[{Tag}]: The sound {id} does not exist.");
            }
            
            // 返回音效参数
            return soundRecord.Volume;
        }
        
        public bool GetMute(int id)
        {
            // 查询音效对象
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord))
            {
                throw new InvalidOperationException($"[{Tag}] Sound (ID:{id}) does not exist.");
            }
            
            // 返回音效参数
            return soundRecord.Mute;
        }
        
        public float GetPitch(int id)
        {
            // 查询音效对象
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord))
            {
                throw new InvalidOperationException($"[{Tag}] Sound (ID:{id}) does not exist.");
            }
            return soundRecord.Pitch;
        }
        
        // === 状态查询 ===
        public bool Validity(int id)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var record)) return false;
            return record.Valid;
        }
        
        // === 逃逸查询 ===
        public ISoundObject RawSoundGet(int id)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord))
            {
                throw new InvalidOperationException($"[{Tag}] Sound (ID:{id}) does not exist.");
            }
            return soundRecord.SoundObject;
        }

    }
}