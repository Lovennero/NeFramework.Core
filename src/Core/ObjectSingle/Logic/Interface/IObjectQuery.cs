namespace Framework.Core.ObjectSingle
{
    public interface IObjectQuery
    {
        // === 查询函数 ===
        bool ObjectHas(int objID);
        ObjectRecord ObjectGet(int objID);
        bool ObjectTryGet(int objID, out ObjectRecord record);

        object ResultGet(int objID);
        bool ValidGet(int objID);
        
        // === 逃逸函数 ===
        IObject RawObjectGet(int objID);
    }
}