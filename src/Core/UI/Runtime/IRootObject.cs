namespace Framework.Core.UI
{
    public interface IRootObject
    {
        // === 控制函数 ===
        void Mount(IGroupObject groupObject, EUILayer layer);
        void UnMount(IGroupObject group);
    }
}