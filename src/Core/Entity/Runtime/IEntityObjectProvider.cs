using System.Threading.Tasks;

namespace Framework.Core.Entity
{
    public interface IEntityObjectProvider
    {
        // === 配置参数 ===
        string Type { get; }

        // === 工厂函数 ===
        ValueTask<IEntityObject> Acquire(int id, string entityName, IEntitySource entitySource);
        void Recycle(IEntityObject entityObject);
    }
}