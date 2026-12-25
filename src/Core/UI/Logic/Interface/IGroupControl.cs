
namespace Framework.Core.UI
{
    public interface IGroupControl
    {
        // === 流程函数 ===
        void PushUI(int groupID, int uiID);
        UIRecord PopUI(int groupID);
    }
}