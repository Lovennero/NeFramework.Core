using System.Collections.Generic;

namespace Framework.Core.Sound
{
    public class SoundGroupRecord
    {
        // === 基础参数 ===
        public int GroupID { get; }
        public string GroupKey { get; }
        public int Priority { get; }

        // === 逻辑参数 ===
        public bool Valid { get; set; }
        public bool Mute { get; set; }
        public float Volume{ get; set; }
        public float Pitch{ get; set; }
        
        // === 成员参数 ===
        public HashSet<int> Members { get; }

        // === 构造函数 ===
        public SoundGroupRecord(int groupID, string groupKey, int priority)
        {
            // 基本参数
            GroupID = groupID;
            GroupKey = groupKey;
            Priority = priority;
            
            // 逻辑参数
            Valid = false;
            Mute = false;
            Volume = 1.0f;
            Pitch = 1.0f;
            
            // 成员参数
            Members = new HashSet<int>();
        }
    }
}