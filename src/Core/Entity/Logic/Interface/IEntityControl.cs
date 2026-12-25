using System.Threading.Tasks;

namespace Framework.Core.Entity
{
    public interface IEntityControl
    {
        // === 控制函数 ===
        ValueTask ShowEntity(int entityID);
        ValueTask HideEntity(int entityID);
        ValueTask MountLogicEntity(int parentId, int childId);
    }
}