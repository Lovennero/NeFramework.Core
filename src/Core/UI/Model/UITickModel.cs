using System;

namespace Framework.Core.UI
{
    internal sealed class UITickModel
    {
        public GroupRecord[] Groups = Array.Empty<GroupRecord>();
        public int GroupCount;
        
        public UIRecord[][] GroupUIs = Array.Empty<UIRecord[]>();
        public int[] GroupUICounts = Array.Empty<int>();
    }
}