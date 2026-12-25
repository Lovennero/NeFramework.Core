using System.Threading.Tasks;

namespace Framework.Core.ObjectSingle
{
    public interface IObjectProvider
    { 
        // === 配置参数 ===
        public string PoolType { get; }
        
        // === 控制逻辑 ===
        ValueTask<IObject> ObjectSpawn(IObjectSource source);
        void ObjectUnSpawn(IObject prefabObj);
    }
}