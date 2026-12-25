using System.Collections.Generic;

namespace Framework.Core.UI
{
    public sealed class GroupRecord
    {
        // === 基本参数 ===
        public int GroupID { get; }
        public string GroupKey { get;}
        public IUIGroupSource GroupSource { get; }
        public int Priority { get; }
        
        // === 逻辑参数 ===
        public bool Valid { get; internal set; }
        
        // === 核心参数 ===
        public IGroupObject GroupObject { get; internal set; }
        
        // === 成员参数 ===
        public HashSet<int> Members { get; }
        public List<int> Stack { get; }

        // === 构造函数 ===
        internal GroupRecord(int groupID, string groupKey, IUIGroupSource groupSource, int priority)
        {
            // 基本参数
            GroupID = groupID;
            GroupKey = groupKey;
            GroupSource = groupSource;
            Priority = priority;
            
            // 逻辑参数
            Valid = false;
            
            // 成员参数
            Members = new HashSet<int>();
            Stack = new List<int>();
        }
    }
}