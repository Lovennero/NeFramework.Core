using System;

namespace Framework.Core.ObjectSingle
{
    internal sealed class ObjectQuery : IObjectQuery
    {
        private const string Tag = "NeIns Object Logic";
        
        // === 缓存数据 ===
        private WorldModel Model { get; }

        // === 构造函数 ===
        public ObjectQuery(WorldModel model)
        {
            Model = model;
        }
        
        // === 查询函数 ===
        public bool ObjectHas(int objID)
        {
            var objRecords = Model.ObjRecords;
            return objRecords.TryGetValue(objID, out var record) && record.Valid;
        }
        
        public ObjectRecord ObjectGet(int objID)
        {
            var objRecords = Model.ObjRecords;
            if (!objRecords.TryGetValue(objID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The instance cache of object {objID} does not exist or is invalid.");
            }
            return record;
        }
        
        public bool ObjectTryGet(int objID, out ObjectRecord record)
        {
            record = null;
            var records = Model.ObjRecords;
            if (!records.TryGetValue(objID, out var tmpRecord) || !tmpRecord.Valid) return false;
            record = tmpRecord;
            return true;
        } 
        
        public object ResultGet(int objID)
        {
            var records = Model.ObjRecords;
            if (!records.TryGetValue(objID, out var objRecord) || !objRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The instance object cache {objID} does not exist or is invalid.");
            }
            return objRecord.Object.Result;
        }
        
        public bool ValidGet(int objID)
        {
            // 查询缓存状态
            var records = Model.ObjRecords;
            if (!records.TryGetValue(objID, out var objRecord) || !objRecord.Valid) return false;
            return true;
        }
        
        // === 逃逸函数 ===
        public IObject RawObjectGet(int objID)
        {
            // 查询实例缓存
            var records = Model.ObjRecords;
            if (!records.TryGetValue(objID, out var objRecord) || !objRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The instance object cache {objID} does not exist or is invalid.");
            }
            return objRecord.Object;
        }
    }
}