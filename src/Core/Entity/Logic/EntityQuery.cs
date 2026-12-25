using System;
using System.Collections.Generic;
using System.Linq;

namespace Framework.Core.Entity
{
    internal sealed class EntityQuery : IEntityQuery
    {
        private const string Tag = "Entity Query Logic";
        
        // === 缓存参数 ===
        private EntityModel Model { get; }

        // === 构造函数 ===
        public EntityQuery(EntityModel model)
        {
            Model = model;
        }
        
        // === 查询函数 ===
        public bool EntityHas(int entityID)
        {
            var entityRecords = Model.Records;
            if (!entityRecords.TryGetValue(entityID, out var entityRecord) || entityRecord.LifePhase != ELifePhase.Active) return false;
            return true;
        }
        public bool EntityHas(int groupID, int id)
        {
            // 查询实体组缓存
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group {groupID} cache does not exist or is invalid.");
            }

            // 进行条件判断
            if (!groupRecord.Members.Contains(id)) return false;
            var records = Model.Records;
            return records.TryGetValue(id, out var record) && record.LifePhase == ELifePhase.Active;
        }

        public EntityRecord EntityGet(int entityID)
        {
            // 检测缓存存在
            var entityRecords = Model.Records;
            if (!entityRecords.TryGetValue(entityID, out var entityRecord))
            {
                throw new InvalidOperationException($"[{Tag}]: The entity record {entityID} does not exist.");
            }

            // 检测对象状态
            if (entityRecord.LifePhase != ELifePhase.Active)
            {
                throw new InvalidOperationException($"[{Tag}]: The entity record {entityID} is not active.");
            }
            return entityRecord;
        }
        public EntityRecord EntityGet(int groupID, int id)
        {
            // 查询实体组缓存
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group cache {groupID} does not exist or is invalid");
            }

            // 查询组实体缓存
            if (!groupRecord.Members.Contains(id))
            {
                throw new InvalidOperationException($"[{Tag}]: The entity {id} does not exist in group {groupID}.");
            }
            
            // 查询实体缓存
            var records = Model.Records;
            if (!records.TryGetValue(id, out var record) || record.LifePhase != ELifePhase.Active)
            {
                throw new InvalidOperationException($"[{Tag}]:Entity (ID:{id}) does not exist.");
            }
            return record;
        }

        public bool EntityTryGet(int entityID, out EntityRecord record)
        {
            record = null;
            var records = Model.Records;
            if (!records.TryGetValue(entityID, out var tmpRecord) || tmpRecord.LifePhase != ELifePhase.Active) return false;
            record = tmpRecord;
            return true;
        }
        public bool EntityTryGet(int groupID, int entityID, out EntityRecord record)
        {
            // 查询实体组缓存
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(groupID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The group cache {groupID} does not exist or is invalid.");
            }

            record = null;
            
            // 查询组子实体
            if (!groupRecord.Members.Contains(entityID)) return false;
            
            // 查询实体缓存
            var records = Model.Records;
            if (!records.TryGetValue(entityID, out var tmpRecord) || tmpRecord.LifePhase != ELifePhase.Active) return false;
            record = tmpRecord;
            return true;
        }
        
        public List<EntityRecord> GroupEntitiesGet(int groupID)
        {
            // 查询实体组缓存
            var groups = Model.GroupRecords;
            if (!groups.TryGetValue(groupID, out var groupRecord))
            {
                throw new InvalidOperationException($"[{Tag}]: Group {groupID} Members infos does not exist.");
            }
            
            // 遍历查询子对象
            var records = Model.Records;
            var members = groupRecord.Members.ToArray();
            var list = new List<EntityRecord>(members.Length);
            foreach (var member in members)
            {
                if (!records.TryGetValue(member, out var record))
                {
                    throw new InvalidOperationException($"[{Tag}]: The entity {member} does not exist.)");
                }
                list.Add(record);
            }
            
            //即时快照
            list.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            return list;
        }
        
        public ELifePhase LifePhaseGet(int entityID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(entityID, out var record)) return ELifePhase.Dead;
            return record.LifePhase;
        }
        public EShowPhase ShowPhaseGet(int entityID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(entityID, out var record))
            {
                throw new InvalidOperationException($"[{Tag}]: The entity record {entityID} dose not exist.");
            }

            if (record.LifePhase == ELifePhase.Active)
            {
                throw new InvalidOperationException($"[{Tag}]: The entity record {entityID} is not active.");
            }
            
            return record.ShowPhase;
        }
        
        // === 逃逸函数 ===
        public IEntityObject GetEntity(int entityID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(entityID, out var record) || record.LifePhase != ELifePhase.Active)
            {
                throw new InvalidOperationException($"[{Tag}]:The entity record {entityID} is not active.");
            }
            return record.EntityObject;
        }
    }
}