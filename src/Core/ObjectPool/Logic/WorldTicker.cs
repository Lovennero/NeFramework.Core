using System;
using Framework.Core.FrameTime;

namespace Framework.Core.ObjectPool
{
    internal sealed class WorldTicker : IWorldTicker
    {
        private const string Tag = "Pool Tick Logic";

        // === 缓存数据 ===
        private WorldModel Model { get; }
        private WorldTickModel TickModel { get; }

        // === 构造函数 ===
        public WorldTicker(WorldModel model, WorldTickModel tickModel)
        {
            // 缓存数据
            Model = model;
            TickModel = tickModel;
        }
        
        // === 遍历i函数 ===
        public void Tick(float logicTime, float realTime)
        {
            Capture();
            TickPoolRegular();
        }

        // === 内联函数 ===
        private void Capture()
        {
            // 查询快照容量
            var poolCount = Model.PoolRecords.Count;
            if (TickModel.Pools.Length < poolCount)
            {
                TickModel.Pools = new PoolRecord[poolCount];
            }
            
            // 存储对象快照
            Model.PoolRecords.Values.CopyTo(TickModel.Pools, 0);
            
            // 清理尾部残留
            var length  = TickModel.Pools.Length;
            if(length > poolCount) Array.Clear(TickModel.Pools, poolCount, length - poolCount);
            
            TickModel.PoolCount = poolCount;
        }
        private void TickPoolRegular()
        {
            var records = Model.ObjRecords;
            var currentTime = FTime.LogicTimeGet();
            
            for (var i = 0; i < TickModel.PoolCount; i++)
            {
                var pool = TickModel.Pools[i];
                if (!pool.Valid) continue;
                
                // 查询清理时长
                if (currentTime < pool.LastEvictTime + pool.EvictTimeout) continue;
                pool.LastEvictTime = currentTime;
                
                // 执行对象池清理
                var minSize = pool.MinSize;
                var idleObjects = pool.IdleObjects;
                var factory = pool.Pool;
                while (idleObjects.Count > minSize)
                {
                    var id = idleObjects.Peek();
                    if (!records.TryGetValue(id, out var record) || !record.Valid)
                    {
                        throw new InvalidOperationException($"[{Tag}]: Idle id {id} in pool {pool.Name} has no valid record.");
                    }

                    if (currentTime < record.LastIdleTime + pool.IdleTimeout) break;
                    
                    // 执行对象清理
                    idleObjects.Dequeue();
                    record.Valid = false;
                    factory.ObjectDestroy(record.Object);
                    records.Remove(id);
                }
            }
        }
    }
}