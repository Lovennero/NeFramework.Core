using System;

namespace Framework.Core.ObjectPool
{
    internal sealed class ObjectQuery : IObjectQuery
    {
        private const string Tag = "Ne ObjPool Object Logic";
        
        // === 缓存参数 ===
        private WorldModel Model { get; }

        // === 构造参数 ===
        public ObjectQuery(WorldModel model)
        {
            Model = model;
        }
        
        // === 查询函数 ===
        public object ObjectGet(int objID)
        {
            var records = Model.ObjRecords;
            if (!records.TryGetValue(objID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The objPool object cache {objID} does not exist or is invalid.");
            }

            return record.Object.Object;
        }
        public bool ValidGet(int objID)
        {
            // 优先查询
            var records = Model.ObjRecords;
            if (!records.TryGetValue(objID, out var record)) return false;
            return record.Valid;
        }
        public EOpObjectStatus StatusGet(int objID)
        {
            var records = Model.ObjRecords;
            if (!records.TryGetValue(objID, out var record) || !record.Valid) return EOpObjectStatus.None;
            return record.Status;
        }

        // === 逃脱出口 ===
        public IObject RawObjectGet(int objID)
        {
            var records = Model.ObjRecords;
            if (!records.TryGetValue(objID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The objPool object cache {objID} does not exist or is invalid.");
            }
            return record.Object;
        }
    }
}