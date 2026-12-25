namespace Framework.Core.UI
{
    public interface IUIObject
    {
        // === 核心参数 ===
        IUI UI { get; }

        // === 控制函数 ===
        void Show();
        void Hide();
    }
}
