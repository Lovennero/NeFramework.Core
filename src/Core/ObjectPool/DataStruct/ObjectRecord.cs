namespace Framework.Core.ObjectPool
{
    public sealed class ObjectRecord
    {
        // === 基本信息 ===
        public int ObjectID { get; }
        public int PoolID { get; }
        public string PoolKey { get; }
        
        // === 核心参数 ===
        public IObject Object { get; internal set; }
        
        // === 逻辑参数 ===
        public bool Valid { get; internal set; }
        public EOpObjectStatus Status { get; internal set; }
        public float LastIdleTime { get; internal set; }
        
        // === 构造函数 ===
        internal ObjectRecord(int objectID, int poolID, string poolKey)
        {
            // 基本信息
            ObjectID = objectID;
            PoolID = poolID;
            PoolKey = poolKey;
            
            // 逻辑参数
            Valid = false;
            Status = EOpObjectStatus.None;
            LastIdleTime = -1;
        }
    }
}