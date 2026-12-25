using System.Collections.Generic;

namespace Framework.Core.Entity
{
    internal sealed class EntityModel
    {
        // === 映射数据 ===
        public Dictionary<string, int> GroupKeyIndex { get; } = new();

        // === 缓存数据 ===
        public readonly Dictionary<int, EntityRecord> Records =  new();
        public readonly Dictionary<int, EntityGroupRecord>  GroupRecords = new();
        
        // === 排序数据 ===
        public readonly List<EntityGroupRecord> GroupSort = new();
        public readonly Dictionary<string, List<EntityRecord>> GroupEntitySorts = new();
        
        // === 逻辑数据 ===
        public int EntityID { get; set; }
        public int GroupID { get; set; }
    }
}