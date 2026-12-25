namespace Framework.Core.Entity
{
    public interface IEntityObject
    {
        // === 核心参数 ===
        public IEntity Entity { get; }
        
        // === 控制函数 ===
        void EntityShow();
        void EntityHide();
    }
}