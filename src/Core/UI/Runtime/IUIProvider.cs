using System.Threading.Tasks;

namespace Framework.Core.UI
{
    public interface IUIProvider
    {
        // === 配置参数 ===
        string Type { get; }

        // === 控制函数 ===
        ValueTask<IUIObject> UIAcquire(int id, string groupName, IUISource source);
        void UIRecycle(IUIObject uiObject);
    }
}
