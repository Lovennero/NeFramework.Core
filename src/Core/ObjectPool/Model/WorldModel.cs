using System.Collections.Generic;

namespace Framework.Core.ObjectPool
{
    internal sealed class WorldModel
    {
        // === 逻辑数据 ===
        public int ObjID { get; set; }
        public int PoolID { get; set; }

        // === 缓存数据 ===
        public Dictionary<int, ObjectRecord> ObjRecords { get; } = new();
        public Dictionary<int, PoolRecord> PoolRecords { get; } = new();

        // === 映射数据 ===
        public Dictionary<string, int> PoolKeyIndex { get; } = new();
    }
}