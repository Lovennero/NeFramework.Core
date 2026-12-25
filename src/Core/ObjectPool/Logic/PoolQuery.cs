using System;

namespace Framework.Core.ObjectPool
{
    internal class PoolQuery : IPoolQuery
    {
        private const string Tag = "Pool Query Logic";

        // === 缓存参数 ===
        private WorldModel Model { get; }

        // === 构造函数 ===
        public PoolQuery(WorldModel model)
        {
            Model = model;
        }

        // === 查询函数 ===
        public bool HasPool(string poolKey)
        {
            // 查询池缓存
            var poolKeyIndex = Model.PoolKeyIndex;
            var poolRecords = Model.PoolRecords;
            
            if (!poolKeyIndex.TryGetValue(poolKey, out var bpID)) return false;
            var record = poolRecords[bpID];
            return record.Valid;
        }
        public PoolRecord GetPool(string poolKey)
        {
            // 查询池缓存
            var poolKeyIndex = Model.PoolKeyIndex;
            var poolRecords = Model.PoolRecords;
            if (!poolKeyIndex.TryGetValue(poolKey, out var poolID))
            {
                throw new InvalidOperationException($"[{Tag}]: The pool {poolKey} does not exist.");
            }

            var poolRecord = poolRecords[poolID];
            if (!poolRecord.Valid)
            { 
                throw new InvalidOperationException($"[{Tag}]: The pool {poolKey} is invalid.");
            }
            
            return poolRecord;
        }
        public bool TryGetPool(string poolKey, out PoolRecord poolRecord)
        {
            poolRecord = null;
            
            // 查询池缓存
            var poolKeyIndex = Model.PoolKeyIndex;
            var poolRecords = Model.PoolRecords;
            if (!poolKeyIndex.TryGetValue(poolKey, out var poolID)) return false;
            
            // 查询池有效
            var tmpRecord = poolRecords[poolID];
            if (!tmpRecord.Valid) return false;
            poolRecord = tmpRecord;
            return true;
        }
        
        public bool ValidGet(int poolID)
        {
            var poolRecords = Model.PoolRecords;
            if (!poolRecords.TryGetValue(poolID, out var poolRecord) || !poolRecord.Valid) return false;
            return true;
        }
    }
}