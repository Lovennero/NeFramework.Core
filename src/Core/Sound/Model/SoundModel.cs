using System.Collections.Generic;

namespace Framework.Core.Sound
{
    internal sealed class SoundModel
    {
        // === 索引参数 ===
        public Dictionary<string, int> GroupKeyIndex { get; } = new();
        
        // === 缓存参数 ===
        public Dictionary<int, SoundRecord> SoundRecords { get; } = new();
        public Dictionary<int, SoundGroupRecord> GroupRecords { get; } = new();
        
        // === 排序参数 ===
        public List<SoundGroupRecord> GroupSort { get; } = new();
        public Dictionary<string, List<SoundRecord>> GroupSoundSorts  { get; } = new();
        
        // === 身份参数 ===
        public int GroupID { get; set; }
        public int SoundID { get; set; }
    }
}