using System.Collections.Generic;

namespace Framework.Core.Entity
{
    public sealed class EntityGroupRecord
    {
        // === 基础参数 ===
        public int GroupID { get; }
        public string GroupName { get; }
        public int Priority { get; }
        public string DIScopeName { get; }
        
        // === 动态参数 ===
        public bool Valid { get; set; }
        public HashSet<int> Members { get; }
        
        internal EntityGroupRecord(int groupID, string groupName, int priority, string diScopeName)
        {
            // 基础参数
            GroupID = groupID;
            GroupName = groupName;
            Priority = priority;
            DIScopeName = diScopeName;
            
            // 逻辑参数
            Valid = false;
            
            // 成员参数
            Members = new HashSet<int>();
        }
    }
}