using System;
using Framework.Core.FrameTime;

namespace Framework.Core.ObjectPool
{
    internal sealed class ObjectRegistry : IObjectRegistry
    {
        private const string Tag = "Pool Logic";

        // === 缓存参数 ===
        private WorldModel Model { get; }

        // === 构造函数 ===
        public ObjectRegistry(WorldModel model)
        {
            // 缓存参数
            Model = model;
        }

        // === 控制函数 ===
        public ObjectRecord ObjectSpawn(int poolID)
        {
            // 查询对象池对象
            var pools =  Model.PoolRecords;
            if (!pools.TryGetValue(poolID, out var poolRecord) || !poolRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: Pool {poolID} does not exist.");
            }
            
            // 查询空闲对象
            var idleObjects = poolRecord.IdleObjects;
            var activateObjects = poolRecord.ActivateObjects;
            var records = Model.ObjRecords;
            if (idleObjects.Count > 0)
            {
                // 获取空闲对象
                var idleID = idleObjects.Dequeue();
                if (!records.TryGetValue(idleID, out var idleRecord) || !idleRecord.Valid)
                {
                    throw new InvalidOperationException($"[{Tag}]: The object cache {idleID} does not exist or is invalid.");
                }
                
                // 同步对象缓存
                activateObjects.Add(idleID);
                idleRecord.Status = EOpObjectStatus.Active;
                idleRecord.LastIdleTime = -1f;
                return idleRecord;
            }
            
            // 同步对象缓存
            var newObjID = Model.ObjID++;

            var newRecord = new ObjectRecord(newObjID, poolRecord.PoolID, poolRecord.Name);
            records.Add(newObjID, newRecord);
            
            var excessObjects = poolRecord.ExcessObjects;
            var totalCount = idleObjects.Count + activateObjects.Count;
            if (totalCount >= poolRecord.MaxSize)
            {
                excessObjects.Add(newObjID);
                newRecord.Status = EOpObjectStatus.Excess;
            }
            else
            {
                activateObjects.Add(newObjID);
                newRecord.Status = EOpObjectStatus.Active;
            }
            
            // 创建对象池对象
            var factory = poolRecord.Pool;
            var neObject = factory.ObjectCreate();
            newRecord.Object = neObject;
            
            // 启动对象周期
            newRecord.Valid = true;
            return newRecord;
        }
        public void ObjectUnSpawn(int poolID, int objID)
        {
            // 查询对象池对象
            var poolRecords = Model.PoolRecords;
            if (!poolRecords.TryGetValue(poolID, out var poolRecord) || !poolRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The pool {poolID} does not exist or is invalid.");
            }
            
            // 查询缓存对象
            var objRecords = Model.ObjRecords;
            if (!objRecords.TryGetValue(objID, out var objRecord) || !objRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The object cache {objID} does not exist or is invalid.");
            }
            
            // 查询父子关系
            if (poolRecord.PoolID != objRecord.PoolID)
            {
                throw new InvalidOperationException($"[{Tag}]: The object {objRecord.ObjectID} does not be provided with pool {poolID}.");
            }
            
            // 查询缓存关系
            var idleObjects = poolRecord.IdleObjects;
            var activateObjects = poolRecord.ActivateObjects;
            var excessObjects = poolRecord.ExcessObjects;
            if (!activateObjects.Contains(objRecord.ObjectID) && !excessObjects.Contains(objRecord.ObjectID))
            {
                throw new InvalidOperationException($"[{Tag}]: The object {objRecord.ObjectID} is not active or excess in pool {poolID}.");
            }
            
            // 同步正常对象
            if (activateObjects.Contains(objRecord.ObjectID))
            {
                activateObjects.Remove(objRecord.ObjectID);
                idleObjects.Enqueue(objRecord.ObjectID);
                
                objRecord.Status = EOpObjectStatus.Idle;
                objRecord.LastIdleTime = FTime.LogicTimeGet();
                
                return;
            }

            // 销毁超额对象
            objRecord.Valid = false;
            objRecord.Status = EOpObjectStatus.None;
            
            var factory = poolRecord.Pool;
            factory.ObjectDestroy(objRecord.Object);
            
            excessObjects.Remove(objRecord.ObjectID);
            objRecords.Remove(objRecord.ObjectID);
        }
    }
}