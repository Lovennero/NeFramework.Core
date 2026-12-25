using System.Collections.Generic;

namespace Framework.Core.UI
{
    internal class UIModel
    {
        // === 索引数据 ===
        public Dictionary<string, int> GroupKeyIndex { get; } = new();

        // === 映射数据 ===
        public RootRecord RootRecord { get; set; }
        public Dictionary<int, GroupRecord> GroupRecords { get; } = new();
        public Dictionary<int, UIRecord> UIRecords { get; } = new();

        // === 排序数据 ===
        public List<GroupRecord> GroupSort { get; } = new();
        public Dictionary<int, List<UIRecord>> GroupsUISort { get; } = new();

        // === 逻辑数据 ===
        public int UIID { get; set; }
        public int GroupID { get; set; }
    }
}