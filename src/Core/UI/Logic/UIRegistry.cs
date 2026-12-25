using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Framework.Core.UI
{
    internal sealed class UIRegistry : IUIRegistry
    {
        private const string Tag = "UI Registry";

        // === 缓存参数 ===
        private UIModel Model { get; }

        // === 辅助服务 ===
        private Dictionary<string, IUIProvider> UIProviders { get; }

        // === 构造函数 ===
        public UIRegistry(UIModel model, IReadOnlyList<IUIProvider> uiProviders)
        {
            Model = model;
            UIProviders = new Dictionary<string, IUIProvider>();
            foreach (var uiProvider in uiProviders)
            {
                UIProviders.Add(uiProvider.Type, uiProvider);
            }
        }
        
        // === 周期函数 ===
        public async ValueTask<UIRecord> UIAcquire(int groupID, string uiName, IUISource source, int priority = 0)
        {
            // 查询对象缓存
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group record {groupID} does not exist or is valid.");
            }

            var type = source.Type;
            if (!UIProviders.TryGetValue(type, out var uiProvider))
            {
                throw new InvalidOperationException($"[{Tag}]: The type of source is invalid.");
            }
            
            // 同步对象缓存
            var objID = Model.UIID++;
            var groupKey = groupRecord.GroupKey;
            var record = new UIRecord(objID, uiName, groupID, groupKey, source, priority);
            var records = Model.UIRecords;
            
            records.Add(objID, record);
            groupRecord.Members.Add(record.ID);
            
            var uiSort = Model.GroupsUISort[groupRecord.GroupID];
            uiSort.Add(record);
            uiSort.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            
            // 创建对象实例
            var groupObj = groupRecord.GroupObject;
            var uiObj = await uiProvider.UIAcquire(record.ID, record.GroupKey, source);
            groupObj.Mount(uiObj);
            record.UIObject = uiObj;
            
            // 启动对象逻辑
            uiObj.UI.OnAcquire();
            record.Valid = true;
            return record;
        }
        
        public async ValueTask UIRecycle(int groupID, int uiID)
        {
            // 查询组对象缓存
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group record {groupID} does not exist or is invalid.");
            }
            
            // 查询对象缓存
            var records = Model.UIRecords;
            if (!records.TryGetValue(uiID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The ui record {uiID} does not exist or invalid.");
            }
            
            // 查询父子关系
            if (!groupRecord.Members.Contains(record.ID))
            {
                throw new InvalidOperationException($"[{Tag}]: The ui {uiID} is not the member of group {groupID}.");
            }
            
            var type = record.Source.Type;
            if (!UIProviders.TryGetValue(type, out var uiProvider))
            {
                throw new InvalidOperationException($"[{Tag}]: The type of source is invalid.");
            }
            
            // 停止对象逻辑
            record.Valid = false;
            
            // 弹出组最新栈
            var stack = groupRecord.Stack;
            var recordIndex = stack.IndexOf(record.ID);

            if (recordIndex >= 0)
            {
                var wasTopUI = recordIndex == stack.Count - 1;
                if (wasTopUI)
                {
                    var topUI = stack[^1];
                    if (!records.TryGetValue(topUI, out var topRecord) || !topRecord.Valid)
                    {
                        throw new InvalidOperationException($"[{Tag}]: The ui record {topUI} does not exist or is invalid.");
                    }
                    topRecord.UIObject.UI.OnRecycle();
                }

                stack.RemoveAt(recordIndex);
            }

            // 隐藏对象实例
            var uiObj = record.UIObject;
            if(record.Shown)
            {
                await record.UIObject.UI.OnHide();
                uiObj.Hide();
                record.Shown = false;
            }
            
            // 执行对象释放
            uiObj.UI.OnRecycle();
            var groupObj = groupRecord.GroupObject;
            groupObj.UnMount(uiObj);
            uiProvider.UIRecycle(uiObj);
            
            // 同步对象缓存
            records.Remove(record.ID);
            groupRecord.Members.Remove(record.ID);
            var uiSort = Model.GroupsUISort[groupRecord.GroupID];
            uiSort.Remove(record);
            uiSort.Sort((a, b) => a.Priority.CompareTo(b.Priority));
        }
    }
}