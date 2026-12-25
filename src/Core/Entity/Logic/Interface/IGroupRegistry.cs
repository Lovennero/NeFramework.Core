using System.Threading.Tasks;

namespace Framework.Core.Entity
{
    public interface IGroupRegistry
    {
        // === 注册函数 ===
        EntityGroupRecord GroupAdd(string groupKey, int priority, string scopeName);
        ValueTask GroupRemove(int groupID);
    }
}