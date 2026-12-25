namespace Framework.Core.UI
{
    internal sealed class RootRecord
    {
        // === 核心参数 ===
        public IRootObject RootObject { get; set; }
        
        // === 逻辑参数 ===
        public bool Valid { get; set; }
    }
}