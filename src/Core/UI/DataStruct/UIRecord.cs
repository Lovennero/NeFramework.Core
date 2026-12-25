namespace Framework.Core.UI
{
    public sealed class UIRecord
    {
        // === 基本信息 ===
        public int ID { get; }
        public string UIName { get; }
        public int GroupID { get; }
        public string GroupKey { get; }
        public IUISource Source { get; }
        public int Priority { get; }
        
        // === 状态信息 ===
        public bool Valid { get; internal set; }
        public bool Shown { get; internal set; }
        
        // === 附属信息 ===
        public IUIObject UIObject { get; internal set; }
        
        internal UIRecord(int id, string uiName, int groupID, string groupKey, IUISource source, int priority)
        {
            // 基本信息
            ID = id;
            UIName = uiName;
            GroupID = groupID;
            GroupKey = groupKey;
            Source = source;
            Priority = priority;
            
            // 状态信息
            Valid = false;
            Shown = false;
            
            // 附属信息
            UIObject = null;
        }
    }
}