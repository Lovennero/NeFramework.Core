using System.Collections.Generic;

namespace Framework.Core.ObjectSingle
{
    internal sealed class WorldModel
    {
        private const string Tag = "Ne Instance Model";
        
        // === 逻辑参数 ===
        public int ObjectID { get; set; }

        // === 缓存参数 ===
        public Dictionary<int, ObjectRecord> ObjRecords { get; } = new();
    }
}