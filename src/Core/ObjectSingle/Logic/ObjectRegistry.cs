using System;
using System.Threading.Tasks;

namespace Framework.Core.ObjectSingle
{
    internal sealed class ObjectRegistry : IObjectRegistry
    {
        private const string Tag = "Os Life Logic";
        
        // === 缓存参数 ===
        private WorldModel Model { get; }

        // === 依赖辅助 ===
        private IObjectProvider Provider { get; }
        
        // === 构造函数 ===
        public ObjectRegistry(WorldModel model,IObjectProvider provider)
        {
            // 缓存参数
            Model = model;
            // 依赖辅助
            Provider = provider;
        }
        
        // === 控制函数 ===
        public async ValueTask<ObjectRecord> ObjectSpawn(IObjectSource source)
        {
            // 同步对象缓存
            var objID = Model.ObjectID++;
            var objRecord = new ObjectRecord(objID, source);
            var objRecords = Model.ObjRecords;
            objRecords.Add(objID, objRecord);
            
            // 执行对象获取
            var osObject = await Provider.ObjectSpawn(source);
            objRecord.Object = osObject;

            // 启动对象逻辑
            objRecord.Valid = true;
            return objRecord;
        }
        public void ObjectUnSpawn(int objID)
        {
            // 查询对象缓存
            var objRecords = Model.ObjRecords;
            if (!objRecords.TryGetValue(objID, out var objRecord) || !objRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The object record {objID} does not exist or is invalid.");
            }
            
            // 停止对象逻辑
            objRecord.Valid = false;
            
            // 执行对象释放
            var osObject = objRecord.Object;
            Provider.ObjectUnSpawn(osObject);
            
            // 同步对象缓存
            objRecords.Remove(objID);
        }
    }
}