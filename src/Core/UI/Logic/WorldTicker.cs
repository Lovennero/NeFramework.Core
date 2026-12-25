
using System;

namespace Framework.Core.UI
{
    internal sealed class WorldTicker : IWorldTicker
    {
        // === 缓存参数 ===
        private UIModel Model { get; }
        private UITickModel TickModel { get; }

        // === 构造函数 ===
        public WorldTicker(UIModel model, UITickModel tickModel)
        {
            // 缓存参数
            Model = model;
            TickModel = tickModel;
        }
        
        // === 遍历函数 ===
        public void Tick(float logicTime, float realTime)
        {
            Capture();
            TickUIRegular(logicTime, realTime);
        }
        
        // === 内联函数 ===
        private void Capture()
        {
            // === 元数据快照 ===
            var groupSort = Model.GroupSort;
            var groupCount = groupSort.Count;

            
            if (TickModel.Groups.Length < groupCount)
            {
                TickModel.Groups = new GroupRecord[groupCount];
                TickModel.GroupUIs = new UIRecord[groupCount][];
                TickModel.GroupUICounts = new int[groupCount];
            }
            
            groupSort.CopyTo(TickModel.Groups, 0);
            TickModel.GroupCount = groupCount;

            for (var i = 0; i < groupCount; i++)
            {
                var group = groupSort[i];
                var uis = Model.GroupsUISort[group.GroupID];
                var uiCount = uis.Count;
                

                if (TickModel.GroupUIs[i] == null || TickModel.GroupUIs[i].Length < uiCount)
                    TickModel.GroupUIs[i] = new UIRecord[Math.Max(uiCount, 4)];

                uis.CopyTo(TickModel.GroupUIs[i], 0);
                TickModel.GroupUICounts[i] = uiCount;
            }
        }
        
        private void TickUIRegular(float logicTime, float realTime)
        {
            for (var i = 0; i < TickModel.GroupCount; i++)
            {
                var uis = TickModel.GroupUIs[i];
                var count = TickModel.GroupUICounts[i];

                for (var j = 0; j < count; j++)
                {
                    var uiRecord = uis[j];
                    if (!uiRecord.Valid) continue;
                    var uiObj = uiRecord.UIObject;
                    uiObj.UI.OnUpdate(logicTime, realTime);
                }
            }
        }
    }
}