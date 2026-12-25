using System.Threading.Tasks;

namespace Framework.Core.Entity
{
    public interface IEntityRegistry
    {
        // === 控制函数 ===
        ValueTask<EntityRecord> AcquireEntity(int groupID, string entityName, IEntitySource entitySource, int priority = 0);
        ValueTask RecycleEntity(int id);
    }
}