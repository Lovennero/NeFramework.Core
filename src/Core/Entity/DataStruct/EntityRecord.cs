using System.Collections.Generic;
using System.Threading.Tasks;

namespace Framework.Core.Entity
{
    public class EntityRecord
    {
        // === 基础参数 ===
        public int ID { get; }
        public string Name { get; }
        public int GroupID { get; }
        public string GroupName { get; }
        public IEntitySource EntitySource { get; }
        public int Priority { get; }
        
        // === 逻辑参数 ===
        public ELifePhase LifePhase { get; set; }
        public TaskCompletionSource<bool> LifeTcs { get; internal set; }
        public EShowPhase ShowPhase { get; set; }
        public TaskCompletionSource<bool> ShowTcs { get; internal set; }

        // === 核心参数 ===
        public IEntityObject EntityObject { get; internal set; }
        
        // === 父子关系 ===
        public int ParentID { get; internal set; }
        public HashSet<int> ChildrenIDs { get; }
        
        // === 构造函数 ===
        internal EntityRecord(int id, string name, int groupID, string groupName, IEntitySource entitySource, int priority)
        {
            // 基本参数
            ID = id;
            Name = name;
            GroupID = groupID;
            GroupName = groupName;
            Priority = priority;
            EntitySource = entitySource;
            
            // 逻辑参数
            LifePhase = ELifePhase.None;
            LifeTcs = null;
            ShowPhase = EShowPhase.Hide;
            ShowTcs = null;
            
            // 父子关系
            ParentID = -1;
            ChildrenIDs = new HashSet<int>();
        }
    }
}