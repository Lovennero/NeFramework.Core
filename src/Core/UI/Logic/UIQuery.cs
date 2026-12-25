using System;
using System.Collections.Generic;

namespace Framework.Core.UI
{
    internal sealed class UIQuery : IUIQuery
    {
        private const string Tag = "UI Query";
        
        // === 缓存参数 ===
        private UIModel Model { get; }
        
        // === 构造函数 ===
        public UIQuery(UIModel model)
        {
            Model = model;
        }
        
        // === 实体查询 ===
        public bool UIHas(int uiID)
        {
            var records = Model.UIRecords;
            if (!records.TryGetValue(uiID, out var record) || !record.Valid) return false;
            return true;
        }

        public UIRecord UIGet(int uiID)
        {
            var records = Model.UIRecords;
            if (!records.TryGetValue(uiID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The ui {uiID} does not exist or is invalid.");
            }
            return record;
        }

        public bool UITryGet(int uiID, out UIRecord record)
        {
            record = null;
            var records = Model.UIRecords;
            if (!records.TryGetValue(uiID, out var tmpRecord) || !tmpRecord.Valid) return false;
            record = tmpRecord;
            return true;
        }
        
        public List<UIRecord> GroupUIsGet(int groupID)
        {
            var records = Model.UIRecords;
            var groups = Model.GroupRecords;
            if (!groups.TryGetValue(groupID, out var group) || !group.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: Group {groupID} does not exist.");
            }

            var list = new List<UIRecord>();
            var members = new int[group.Members.Count];
            group.Members.CopyTo(members, 0);
            foreach (var recordID in members)
            {
                if (!records.TryGetValue(recordID, out var record) || !record.Valid)
                {
                    throw new InvalidOperationException($"[{Tag}]: Record {recordID} does not exist.");
                }
                list.Add(record);
            }
            
            list.Sort((a,b) => a.Priority.CompareTo(b.Priority));
            return list;
        }

        
        public bool UIHas(int groupID, int uiID)
        {
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group record {groupID} does not exist or is invalid.");
            }

            if (!groupRecord.Members.Contains(uiID)) return false;
            return true;
        }
        
        public UIRecord UIGet(int groupID, int uiID)
        {
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group record {groupID} does not exist or is invalid.");
            }
            
            var records = Model.UIRecords;
            if (!records.TryGetValue(uiID, out var record))
            {
                throw new InvalidOperationException($"[{Tag}]: The ui {uiID} does not exist or is invalid.");
            }

            if (!groupRecord.Members.Contains(uiID))
            {
                throw new InvalidOperationException($"[{Tag}]: The ui {uiID} is not a member of group {groupID}");
            }
            return record;
        }

        public bool UITryGet(int groupID, int uiID, out UIRecord record)
        {
            record = null;
            
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group record {groupID} does not exist or is invalid.");
            }

            var records = Model.UIRecords;
            if (!records.TryGetValue(uiID, out var tmpRecord) || !tmpRecord.Valid) return false;
            if (!groupRecord.Members.Contains(uiID)) return false;
            
            record = tmpRecord;
            return true;
        }
        
        // === 状态查询 ===
        public bool ValidGet(int id)
        {
            var records = Model.UIRecords;
            if (!records.TryGetValue(id, out var record)) return false;
            return record.Valid;
        }
        
        public bool VisibleGet(int id)
        {
            var records = Model.UIRecords;
            if (!records.TryGetValue(id, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]:UI(ID:{id}) not found.)");
            }
            return record.Shown;
        }
        
        // === 逃逸查询 ===
        public IUIObject RawUIObjGet(int id)
        {
            var records = Model.UIRecords;
            if (!records.TryGetValue(id, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]:UI(ID:{id}) not found.)");
            }
            return record.UIObject;
        }
    }
}