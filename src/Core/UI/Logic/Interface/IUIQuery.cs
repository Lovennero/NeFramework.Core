using System.Collections.Generic;

namespace Framework.Core.UI
{
    public interface IUIQuery
    {
        bool UIHas(int uiID);
        UIRecord UIGet(int uiID);
        bool UITryGet(int uiID, out UIRecord record);
        List<UIRecord> GroupUIsGet(int groupID);
        
        bool UIHas(int groupID, int uiID);
        UIRecord UIGet(int groupID, int uiID);
        bool UITryGet(int groupID, int uiID, out UIRecord record);
        
        // === 状态查询 ===
        bool ValidGet(int id);
        bool VisibleGet(int id);
        
        // === 逃逸查询 ===
        IUIObject RawUIObjGet(int id);
    }
}