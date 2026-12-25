using System.Threading.Tasks;

namespace Framework.Core.UI
{
    public interface IUIControl
    {
        // === 控制函数 ===
        public ValueTask ShowUI(int id);
        public ValueTask HideUI(int id);
    }
}