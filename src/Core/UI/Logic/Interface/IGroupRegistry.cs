using System.Threading.Tasks;

namespace Framework.Core.UI
{
    public interface IGroupRegistry
    {
        // === 周期函数 ===
        ValueTask<GroupRecord> GroupAcquire(string groupName, IUIGroupSource groupSource, int priority, EUILayer layer);
        ValueTask GroupRecycle(int groupID);
    }
}