using System;
using System.Collections.Generic;

namespace Framework.Core.UI
{
    internal sealed class GroupControl : IGroupControl
    {
        private const string Tag = "UI Group Logic";
        
        // === 缓存参数 ===
        private UIModel Model { get; }
        
        // === 周期函数 ===
        public GroupControl(UIModel uiModel)
        {
            // 缓存参数
            Model = uiModel;
        }
        
        // === 流程函数 ===
        public void PushUI(int groupID, int uiID)
        {
            var groups = Model.GroupRecords;
            if (!groups.TryGetValue(groupID, out var group) || !group.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupID} does not exist or invalid.");
            }
            
            var records = Model.UIRecords;
            if (!records.TryGetValue(uiID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The ui {uiID} does not exist or invalid.");
            }

            if (!group.Members.Contains(record.ID))
            {
                throw new InvalidOperationException($"[{Tag}]: The ui {uiID} is not the member of Group {groupID}.");
            }

            if (group.Stack.Count > 0)
            {
                var oldUI = group.Stack[^1];
                if (!records.TryGetValue(oldUI, out var oldRecord) || !oldRecord.Valid)
                {
                    throw new InvalidOperationException($"[{Tag}]: UI: {oldUI} was removed from the stack illegally.");
                }
                var uiObj = oldRecord.UIObject;
                uiObj.UI.OnBlur();
            }
            
            group.Stack.Add(record.ID);
        }
        
        public UIRecord PopUI(int groupID)
        {
            var groups = Model.GroupRecords;
            if (!groups.TryGetValue(groupID, out var group) || !group.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: Group: {groupID} does not exist.");
            }

            if (group.Stack.Count <= 0) return null;
            
            var recordIndex = group.Stack.Count - 1;
            var recordID =  group.Stack[recordIndex];
            
            var records =  Model.UIRecords;
            if (!records.TryGetValue(recordID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: UI: {recordID} was removed illegally when ui in the stack.");
            }
            group.Stack.RemoveAt(recordIndex);

            if (group.Stack.Count <= 0) return record;
            
            var topUi =  group.Stack[^1];
            if (!records.TryGetValue(topUi, out var topRecord) || !topRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: UI: {topUi} was removed illegally when ui in the stack.");
            }
            var uiObj = topRecord.UIObject;
            uiObj.UI.OnFocus();

            return record;
        }
    }
}