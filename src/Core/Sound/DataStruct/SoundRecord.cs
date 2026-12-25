namespace Framework.Core.Sound
{
    public class SoundRecord
    {
        // === 基本信息 ===
        public int ID { get; }
        public string Name { get; }
        public int GroupID { get; }
        public string GroupKey { get; }
        public ISoundObjectSource ObjectSource { get; }
        public int Priority { get; }
        
        // === 核心参数 ===
        public ISoundClip SoundClip { get; internal set; }
        public ISoundObject SoundObject { get; internal set; }
        
        // === 逻辑信息 ===
        public bool Mute { get; set; }
        public float Volume{ get; set; }
        public float Pitch{ get; set; }
        
        public bool Valid { get; set; }
        
        // === 构造函数 ===
        internal SoundRecord(int id, string name, int groupID, string groupKey, ISoundObjectSource objectSource, int priority)
        {
            // 基本参数
            ID = id;
            Name = name;
            GroupID = groupID;
            GroupKey = groupKey;
            ObjectSource = objectSource;
            Priority = priority;
            
            // 逻辑参数
            Mute = false;
            Volume = 1.0f;
            Pitch = 1.0f;
            
            Valid = false;
            SoundObject = null;
        }
    }
}