using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Framework.Core.FrameLog;

namespace Framework.Core.ObjectPool
{
    internal sealed class PoolRegistry : IPoolRegistry
    {
        private const string Tag =  "Pool Lifecycle Logic";
        
        // === 缓存参数 ===
        private WorldModel Model { get; }

        // === 辅助服务 ===
        private Dictionary<string, IPoolProvider> PoolProviders { get; }

        // === 构造函数 ===
        public PoolRegistry(WorldModel model, IReadOnlyList<IPoolProvider> poolProviders)
        {
            // 缓存参数
            Model = model;
            // 辅助服务
            PoolProviders = new Dictionary<string, IPoolProvider>();
            foreach (var provider in poolProviders)
            {
                PoolProviders.Add(provider.PoolType, provider);
            }
        }

        // === 周期函数 ===
        public async ValueTask<PoolRecord> PoolCreate(string poolKey, IPoolSource poolSource, PoolParams poolParams)
        {
            // 进行索引转换
            var poolKeyIndex = Model.PoolKeyIndex;
            var poolRecords = Model.PoolRecords;
            
            // 查询池缓存
            if (poolKeyIndex.TryGetValue(poolKey, out var poolID))
            {
                var poolRecord = poolRecords[poolID];
                if (poolRecord.Valid) throw new InvalidOperationException($"[{Tag}]: The pool {poolKey} has already exist.");
                throw new InvalidOperationException($"[{Tag}]: The pool {poolKey} already exists.");
            }
            
            // 工厂存在判断
            if (!PoolProviders.TryGetValue(poolSource.PoolType, out var poolProvider))
            {
                throw new InvalidOperationException($"[{Tag}]: The pool provider {poolSource.PoolType} does not exist.");
            }
            
            // 同步对象池缓存
            var newPoolID = Model.PoolID++;
            var newPoolRecord = new PoolRecord(newPoolID, poolKey, poolSource, poolParams);
            
            poolKeyIndex.Add(poolKey, newPoolID);
            poolRecords.Add(newPoolID, newPoolRecord);
            
            // 执行工厂创建
            var pool = await poolProvider.PoolAcquire(poolSource);
            newPoolRecord.Pool = pool;
            
            // 启动对象池对象
            newPoolRecord.Valid = true;
            return newPoolRecord;
        }
        public void PoolRelease(int poolID)
        {
            // 查询对象池缓存
            var pools = Model.PoolRecords;
            if (!pools.TryGetValue(poolID, out var poolRecord) || !poolRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The pool cache {poolID} does not exist or is invalid.");
            }

            var poolType = poolRecord.PoolSource.PoolType;
            if (!PoolProviders.TryGetValue(poolType, out var poolProvider))
            {
                throw new InvalidOperationException($"[{Tag}]: Channel provider {poolType} does not exist.");
            }
            
            // 重置对象池标识
            poolRecord.Valid = false;
            
            // 回收活跃对象
            var pool = poolRecord.Pool;
            var records = Model.ObjRecords;
            var idleObjects = poolRecord.IdleObjects;
            var activeObjects = poolRecord.ActivateObjects;

            var activeObjectsSnap = activeObjects.ToArray();
            foreach (var id in activeObjectsSnap)
            {
                // 缓存同步查询
                if (!records.TryGetValue(id, out var record) || !record.Valid)
                {
                    // 正常使用不可达
                    throw new InvalidOperationException($"[{Tag}]: Active id {id} in pool {poolID} has no valid record.");
                }
                
                // 终止对象逻辑
                record.Valid = false;
                
                // 销毁超额对象
                pool.ObjectDestroy(record.Object);
                
                // 同步对象缓存
                activeObjects.Remove(id);
                records.Remove(id);
            }
            
            // 回收待机对象
            var idleCount = idleObjects.Count;
            for (var i = 0; i < idleCount; i++)
            {
                // 查询缓存同步
                var id = idleObjects.Dequeue();
                if (!records.TryGetValue(id, out var record) || !record.Valid)
                {
                    throw new InvalidOperationException($"[{Tag}]: Idle id {id} in pool {poolID} has no valid record.");
                }
                
                // 终止对象逻辑
                record.Valid = false;
                
                // 销毁超额对象
                pool.ObjectDestroy(record.Object);
                
                // 同步对象缓存
                records.Remove(id);
            }
            
            // 回收超频对象
            var excessObjects = poolRecord.ExcessObjects;
            var excessObjectsSnap = excessObjects.ToArray();
            foreach (var id in excessObjectsSnap)
            {
                // 缓存同步查询
                if (!records.TryGetValue(id, out var record) || !record.Valid)
                {
                    // 正常使用不可达
                    throw new InvalidOperationException($"[{Tag}]: Excess id {id} in pool {poolID} has no valid record.");
                }
                
                // 同步对象缓存
                excessObjects.Remove(id);
                
                // 终止对象逻辑
                record.Valid = false;
                
                // 销毁超额对象
                pool.ObjectDestroy(record.Object);
                
                // 同步对象缓存
                records.Remove(id);
            }
            
            // 释放资源缓存
            poolProvider.PoolRecycle(pool);
            
            // 移除对象池缓存
            pools.Remove(poolID);
        }
    }
}