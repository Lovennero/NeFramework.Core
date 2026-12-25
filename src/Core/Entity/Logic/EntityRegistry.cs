using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Framework.Core.Entity
{
    internal sealed class EntityRegistry : IEntityRegistry
    {
        private const string Tag = "Entity Group Logic";
        
        // === 缓存参数 ===
        private EntityModel Model { get; }

        // === 依赖服务 ===
        private Dictionary<string, IEntityObjectProvider> EntityProviders { get; }

        // === 构造函数 ===
        public EntityRegistry(EntityModel model, IReadOnlyList<IEntityObjectProvider> providers)
        {
            // 缓存参数
            Model = model;
            // 依赖服务
            EntityProviders = new Dictionary<string, IEntityObjectProvider>();
            foreach (var provider in providers)
            {
                EntityProviders.Add(provider.Type, provider);
            }
        }
        
        // === 控制函数 ===
        public async ValueTask<EntityRecord> AcquireEntity(int groupID, string entityName, IEntitySource entitySource, int priority = 0)
        {
            // 实体组存在检测
            var groups = Model.GroupRecords;
            if (!groups.TryGetValue(groupID,out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: Group {groupID} does not exist.");
            }
            
            // 工厂存在检测
            var sourceType = entitySource.SourceType;
            if (!EntityProviders.TryGetValue(sourceType, out var provider))
            {
                throw new InvalidOperationException($"[{Tag}]: The pool provider {sourceType} does not exist.");
            }
            
            // 创建实体缓存
            var id = Model.EntityID++;
            
            // 同步实体缓存
            var record = new EntityRecord(id, entityName, groupRecord.GroupID, groupRecord.GroupName, entitySource, priority);
            
            // 同步实体缓存
            var records = Model.Records;
            records.Add(record.ID, record);
            groupRecord.Members.Add(record.ID);
            var entitySort = Model.GroupEntitySorts[record.GroupName];
            entitySort.Add(record);
            entitySort.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            
            // 设置实体状态
            record.LifePhase = ELifePhase.Acquiring;
            record.LifeTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            // 获取预制体对象
            var entity = await provider.Acquire(record.ID, record.Name, record.EntitySource);
            record.EntityObject = entity;

            // 执行对象周期
            await record.EntityObject.Entity.OnAcquire();

            // 标记完成加载
            record.LifePhase = ELifePhase.Active;
            record.LifeTcs.SetResult(true);
            
            // 返回对象记录
            return record;
        }
        public async ValueTask RecycleEntity(int id)
        {
            // 查询对象缓存
            var records = Model.Records;
            if (!records.TryGetValue(id, out var record))
            {
                throw new InvalidOperationException($"[{Tag}]:entity record (ID:{id}) does not exist.");
            }
            
            // 工厂存在检测
            var sourceType = record.EntitySource.SourceType;
            if (!EntityProviders.TryGetValue(sourceType, out var provider))
            {
                throw new InvalidOperationException($"[{Tag}]: The pool provider {sourceType} does not exist.");
            }
            
            if (record.LifePhase == ELifePhase.Acquiring) await record.LifeTcs.Task;
            if (record.LifePhase == ELifePhase.Recycling) { await record.LifeTcs.Task; return; }
            if (record.LifePhase == ELifePhase.Dead) return;
            
            // 开启回收任务
            record.LifePhase = ELifePhase.Recycling;
            record.LifeTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                
            // 递归回收实体
            var children = record.ChildrenIDs.ToArray();
            foreach (var childId in children)
            {
                await RecycleEntity(childId);
            }
                
            // 隐藏实体对象
            if (record.ShowPhase == EShowPhase.Showing) await record.ShowTcs.Task;
            if (record.ShowPhase == EShowPhase.Hiding) await record.ShowTcs.Task;
            if (record.ShowPhase == EShowPhase.Show)
            {
                record.ShowPhase = EShowPhase.Hiding;
                await record.EntityObject.Entity.OnHide();
                record.EntityObject.EntityHide();
                record.ShowPhase = EShowPhase.Hide;
            }
                
            // 回收实例对象
            await record.EntityObject.Entity.OnRecycle();
            provider.Recycle(record.EntityObject);
                
            // 移除父子对象
            if (record.ParentID != -1 && Model.Records.TryGetValue(record.ParentID, out var parentRecord))
            {
                parentRecord.ChildrenIDs.Remove(record.ID);
            }
                
            // 移除缓存对象
            var groupEntitySorts = Model.GroupEntitySorts;
            groupEntitySorts[record.GroupName].Remove(record);

            records.Remove(record.ID);

            var groupRecords = Model.GroupRecords;
            groupRecords[record.GroupID].Members.Remove(record.ID);
                
            // 标记死亡阶段
            record.LifePhase = ELifePhase.Dead;
            record.LifeTcs.TrySetResult(true);
        }
    }
}