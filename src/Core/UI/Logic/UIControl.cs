using System;
using System.Threading.Tasks;

namespace Framework.Core.UI
{
    internal sealed class UIControl : IUIControl
    {
        private const string Tag = "UI Logic";
        
        // === 缓存参数 ===
        private UIModel Model { get; }
        
        // === 构造函数 ===
        public UIControl(UIModel model)
        {
            // 缓存参数
            Model = model;
        }
        
        // === 控制函数 ===
        public async ValueTask ShowUI(int id)
        {
            var uiRecords = Model.UIRecords;
            if (!uiRecords.TryGetValue(id, out var uiRecord) || !uiRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]:UI(ID:{id}) not found.)");
            }

            if (!uiRecord.Shown)
            {
                var uiObj = uiRecord.UIObject;
                uiObj.Show();
                await uiObj.UI.OnShow();
                uiRecord.Shown = true;
            }
        }
        
        public async ValueTask HideUI(int id)
        {
            var uiRecords = Model.UIRecords;
            if (!uiRecords.TryGetValue(id, out var uiRecord) || !uiRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]:UI(ID:{id}) not found.)");
            }
            
            if(uiRecord.Shown)
            {
                var uiObj = uiRecord.UIObject;
                await uiObj.UI.OnHide();
                uiObj.Hide();
                uiRecord.Shown = false;
            }
        }
    }
}