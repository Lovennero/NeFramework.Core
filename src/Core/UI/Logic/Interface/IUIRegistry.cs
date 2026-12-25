using System.Threading.Tasks;

namespace Framework.Core.UI
{
    public interface IUIRegistry
    {
        // === 周期函数 ===
        ValueTask<UIRecord> UIAcquire(int groupID, string uiName, IUISource source, int priority = 0);
        ValueTask UIRecycle(int groupID, int uiID);
    }
}