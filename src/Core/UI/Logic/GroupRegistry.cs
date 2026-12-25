using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Framework.Core.UI
{
    internal sealed class GroupRegistry : IGroupRegistry
    {
        private const string Tag = "UI Group Lifecycle Logic";
        
        // === 缓存参数 ===
        private UIModel Model { get; }

        // === 辅助服务 ===
        private Dictionary<string, IGroupProvider> GroupProviders { get; }
        private Dictionary<string, IUIProvider> UIProviders { get; }
        
        // === 构造函数 ===
        public GroupRegistry(UIModel model, IReadOnlyList<IGroupProvider> groupProviders, IReadOnlyList<IUIProvider> uiProviders)
        {
            // 缓存参数
            Model = model;
            // 辅助服务
            GroupProviders = new Dictionary<string, IGroupProvider>();
            foreach (var groupProvider in groupProviders)
            {
                GroupProviders.Add(groupProvider.Type, groupProvider);
            }
            
            UIProviders = new Dictionary<string, IUIProvider>();
            foreach (var uiProvider in uiProviders)
            {
                UIProviders.Add(uiProvider.Type, uiProvider);
            }
        }
        
        // === 周期函数 ===
        public async ValueTask<GroupRecord> GroupAcquire(string groupName, IUIGroupSource groupSource, int priority, EUILayer layer)
        {
            var groupKeyIndex = Model.GroupKeyIndex;
            if (groupKeyIndex.TryGetValue(groupName, out var groupID))
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupName} has already exist.");
            }

            var rootRecord = Model.RootRecord;
            if (rootRecord == null || !rootRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The root does not exist or is invalid.");
            }

            var type = groupSource.Type;
            if (!GroupProviders.TryGetValue(type, out var groupProvider))
            {
                throw new InvalidOperationException($"[{Tag}]: The type of source is invalid.");
            }
            
            // 同步对象缓存
            groupID = Model.GroupID++;
            var groupRecord = new GroupRecord(groupID, groupName, groupSource, priority);
            
            var groupRecords = Model.GroupRecords;
            groupRecords.Add(groupRecord.GroupID, groupRecord);
            groupKeyIndex.Add(groupRecord.GroupKey, groupRecord.GroupID);
            
            var groupSort = Model.GroupSort;
            groupSort.Add(groupRecord);
            groupSort.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            
            var uiSort = Model.GroupsUISort;
            uiSort.Add(groupRecord.GroupID, new List<UIRecord>());
            
            // 执行对象创建
            var groupObj = await groupProvider.GroupAcquire(groupRecord.GroupKey, groupRecord.GroupSource);
            var rootObj = rootRecord.RootObject;
            rootObj.Mount(groupObj, layer);
            groupRecord.GroupObject = groupObj;
            
            // 启动对象逻辑
            groupRecord.Valid = true;
            return groupRecord;
        }
        
        public async ValueTask GroupRecycle(int groupID)
        {
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID,out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupID} does not exist or is invalid.");
            }
            
            var rootRecord = Model.RootRecord;
            if (rootRecord == null || !rootRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The root does not exist or is invalid.");
            }
            
            var groupType = groupRecord.GroupSource.Type;
            if (!GroupProviders.TryGetValue(groupType, out var groupProvider))
            {
                throw new InvalidOperationException($"[{Tag}]: The type of source is invalid.");
            }
            
            // 停止对象逻辑
            groupRecord.Valid = false;
            
            // 执行对象释放
            var groupsUISort = Model.GroupsUISort;
            var records = Model.UIRecords;
            var snapshot = groupsUISort[groupID].ToArray();
            var groupObj = groupRecord.GroupObject;
            for (var i = snapshot.Length - 1; i >= 0; i--)
            {
                var record = snapshot[i];
                var uiType = record.Source.Type;
                if (!UIProviders.TryGetValue(uiType, out var uiProvider))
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
                groupObj.UnMount(uiObj);
                uiProvider.UIRecycle(uiObj);
            
                // 同步对象缓存
                records.Remove(record.ID);
                groupRecord.Members.Remove(record.ID);
                var uiSort = Model.GroupsUISort[groupRecord.GroupID];
                uiSort.Remove(record);
                uiSort.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            }
            
            // 销毁组对象实例
            var rootObj = rootRecord.RootObject;
            rootObj.UnMount(groupObj);
            groupProvider.GroupRecycle(groupObj);
            
            // 同步组对象缓存
            var groupSort = Model.GroupSort;
            groupSort.Remove(groupRecord);
            groupsUISort.Remove(groupID);
            
            groupRecords.Remove(groupID);
            var groupKeyIndex = Model.GroupKeyIndex;
            var groupKey = groupRecord.GroupKey;
            groupKeyIndex.Remove(groupKey);
        }
    }
}