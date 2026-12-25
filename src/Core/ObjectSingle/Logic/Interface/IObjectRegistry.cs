using System.Threading.Tasks;

namespace Framework.Core.ObjectSingle
{
    public interface IObjectRegistry
    {
        // === 控制函数 ===
        public ValueTask<ObjectRecord> ObjectSpawn(IObjectSource source);
        public void ObjectUnSpawn(int objID);
    }
}