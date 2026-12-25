using System.Threading.Tasks;

namespace Framework.Core.UI
{
    public interface IGroupProvider
    {
        // === 配置参数 ===
        string Type { get; }

        // === 周期函数 ===
        ValueTask<IGroupObject> GroupAcquire(string groupName, IUIGroupSource groupSource);
        void GroupRecycle(IGroupObject groupObject);
    }
}