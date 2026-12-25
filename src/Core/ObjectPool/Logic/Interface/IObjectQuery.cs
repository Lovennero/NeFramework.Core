namespace Framework.Core.ObjectPool
{
    public interface IObjectQuery
    {
        // === 查询函数 ===
        public object ObjectGet(int objID);
        bool ValidGet(int objID);
        EOpObjectStatus StatusGet(int objID);
        
        // === 逃逸函数 ===
        IObject RawObjectGet(int objID);
    }
}