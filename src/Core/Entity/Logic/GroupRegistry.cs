using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Framework.Core.Entity
{
    internal sealed class GroupRegistry : IGroupRegistry
    {
        private const string Tag = "Entity Group Logic";
        
        // === 缓存数据 ===
        private EntityModel Model { get; }

        // === 辅助服务 === 
        private IEntityObjectProvider ObjectProvider { get; }
        
        // === 构造函数 ===
        public GroupRegistry(EntityModel model, IEntityObjectProvider objectProvider)
        {
            // 缓存数据
            Model = model;
            // 辅助服务
            ObjectProvider = objectProvider;
        }
        
        // === 周期函数 ===
        public EntityGroupRecord GroupAdd(string groupKey, int priority, string scopeName)
        {
            // 检测实体组对象
            var groupKeyIndex = Model.GroupKeyIndex;
            if (groupKeyIndex.TryGetValue(groupKey, out var groupID))
            {
                throw new InvalidOperationException($"[{Tag}]: The entity group {groupKey} has already exist.");
            }
            
            // 创建实体组缓存
            groupID = Model.GroupID++;
            var groupRecord = new EntityGroupRecord(groupID, groupKey, priority, scopeName);
            
            // 同步实例组缓存
            groupKeyIndex.Add(groupKey, groupRecord.GroupID);
            var groupRecords = Model.GroupRecords;
            groupRecords.Add(groupRecord.GroupID, groupRecord);

            var groupSort = Model.GroupSort;
            groupSort.Add(groupRecord);
            groupSort.Sort((a, b) => a.Priority.CompareTo(b.Priority));

            var groupEntitySorts = Model.GroupEntitySorts;
            groupEntitySorts.Add(groupRecord.GroupName, new List<EntityRecord>());
            
            // 标记组别有效
            groupRecord.Valid = true;
            return groupRecord;
        }
        public async ValueTask GroupRemove(int groupID)
        {
            // 检测实体组对象
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupID} does not exist or is invalid.");
            }

            // 标记组别无效
            groupRecord.Valid = false;
            
            // 遍历回收实体
            var members = groupRecord.Members;
            var membersSnap = members.ToArray();
            foreach (var memberSnap in membersSnap)
            {
                // 重复移除检测
                if (!members.Contains(memberSnap)) continue;
                await RecycleEntity(memberSnap);
            }
            
            // 同步实体组缓存
            groupRecords.Remove(groupRecord.GroupID);
            
            var groupKeyIndex = Model.GroupKeyIndex;
            groupKeyIndex.Remove(groupRecord.GroupName);
            
            var groupSort = Model.GroupSort;
            groupSort.Remove(groupRecord);
            
            var groupEntitySorts = Model.GroupEntitySorts;
            groupEntitySorts.Remove(groupRecord.GroupName);
        }
        
        // === 内联方法 ===
        private async ValueTask RecycleEntity(int id)
        {
            // 查询对象缓存
            var records = Model.Records;
            if (!records.TryGetValue(id, out var record))
            {
                throw new InvalidOperationException($"[{Tag}]:entity record (ID:{id}) does not exist.");
            }
            
            // 等待任务执行
            if (record.LifeTcs != null) await record.LifeTcs.Task;
            if (record.LifePhase == ELifePhase.None) return;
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
            if (record.ShowTcs != null) await record.ShowTcs.Task;
            if (record.ShowPhase != EShowPhase.Hide)
            {
                record.ShowPhase = EShowPhase.Hiding;
                record.ShowTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

                await record.EntityObject.Entity.OnHide();
                record.EntityObject.EntityHide();

                record.ShowPhase = EShowPhase.Hide;
                record.ShowTcs.TrySetResult(true);
            }
            
            // 回收实例对象
            await record.EntityObject.Entity.OnRecycle();
            ObjectProvider.Recycle(record.EntityObject);
            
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