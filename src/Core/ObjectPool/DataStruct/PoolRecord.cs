using System.Collections.Generic;

namespace Framework.Core.ObjectPool
{
    public sealed class PoolRecord
    {
        // === 基本信息 ===
        public int PoolID { get; }
        public string Name { get; }
        public IPoolSource PoolSource { get; }

        // === 配置信息 ===
        public int MinSize { get; }
        public int MaxSize { get; }
        public float IdleTimeout { get; }
        public float EvictTimeout { get; }

        // === 核心参数 ===
        public IPool Pool { get; internal set; }
        
        // === 逻辑参数 ===
        public bool Valid { get; internal set; }
        public float LastEvictTime { get; internal set; }
        
        // === 成员关系 ===
        internal Queue<int> IdleObjects { get; }
        internal HashSet<int> ActivateObjects { get; }
        internal HashSet<int> ExcessObjects { get; }
        
        // === 构造函数 ===
        internal PoolRecord(int poolID, string name, IPoolSource poolSource, PoolParams poolParams)
        {
            // 基本信息
            PoolID = poolID;
            Name = name;
            PoolSource = poolSource;
            
            // 配置参数
            MinSize = poolParams.MinSize;
            MaxSize = poolParams.MaxSize;
            IdleTimeout = poolParams.IdleTimeout;
            EvictTimeout = poolParams.EvictTimeout;
            
            // 逻辑参数
            Valid = true;
            LastEvictTime = -1f;
            IdleObjects = new Queue<int>();
            ActivateObjects = new HashSet<int>();
            ExcessObjects = new HashSet<int>();
        }
    }
}