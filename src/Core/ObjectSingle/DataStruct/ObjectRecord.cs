namespace Framework.Core.ObjectSingle
{
    public sealed class ObjectRecord
    {
        // === 基本信息 ===
        public int ObjectID { get; }
        public IObjectSource Source { get; }

        // === 核心参数 ===
        public IObject Object { get; internal set; }

        // === 逻辑参数 ===
        public bool Valid { get; internal set; }
        
        // === 构造函数 ===
        internal ObjectRecord(int objectID, IObjectSource source)
        {
            // 基本信息
            ObjectID = objectID;
            Source = source;
        }
    }
}