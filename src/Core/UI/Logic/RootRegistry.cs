using System;

namespace Framework.Core.UI
{
    internal class RootRegistry : IRootRegistry
    {
        private const string Tag = "Root Registry";

        // === 缓存参数 ===
        private UIModel Model { get; }

        // === 辅助服务 ===
        private IRootObjectProvider RootObjectProvider { get; }
        
        // === 构造函数 ===
        public RootRegistry(UIModel model, IRootObjectProvider rootObjectProvider)
        {
            // 缓存参数
            Model = model;
            // 辅助服务
            RootObjectProvider = rootObjectProvider;
        }
        
        // === 周期函数 ===
        public void RootAcquire()
        {
            var rootRecord = new RootRecord();
            Model.RootRecord = rootRecord;
            
            var rootObj = RootObjectProvider.RootAcquire();
            rootRecord.RootObject = rootObj;
            
            rootRecord.Valid = true;
        }

        public void RootRelease()
        {
            var rootRecord = Model.RootRecord;
            if (rootRecord == null || !rootRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The root does not exist or is invalid.");
            }
            
            rootRecord.Valid = false;
            
            var rootObj = rootRecord.RootObject;
            RootObjectProvider.RootRecycle(rootObj);

            Model.RootRecord = null;
        }
    }
}