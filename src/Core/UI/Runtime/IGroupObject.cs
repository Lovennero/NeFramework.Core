namespace Framework.Core.UI
{
    public interface IGroupObject
    {
        // === 控制函数 ===
        void Mount(IUIObject uiObject);
        void UnMount(IUIObject uiObject);
    }
}