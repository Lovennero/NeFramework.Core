using System;

namespace Framework.Core.Entity
{
    internal sealed class WorldTickLogic : IWorldTickLogic
    {
        private const string Tag = "Entity Tick Logic";
        
        // === 存储数据 ===
        private EntityModel Model { get; }
        private EntityTickModel TickModel { get; }

        // === 构造函数 ===
        public WorldTickLogic(EntityModel model, EntityTickModel tickModel)
        {
            // 存储数据
            Model = model;
            TickModel = tickModel;
        }
        
        // === 周期函数 ===
        public void Tick(float logicTime, float realTime)
        {
            TickCapture();
            TickRegular(logicTime, realTime);
        }

        // === 内联函数 ===
        private void TickCapture()
        {
            // === 元数据快照 ===
            var groupSort = Model.GroupSort;
            var groupCount = groupSort.Count;
            
            if (TickModel.Groups.Length < groupCount)
            {
                TickModel.Groups = new EntityGroupRecord[groupCount];
                TickModel.GroupEntities = new EntityRecord[groupCount][];
                TickModel.GroupEntityCounts = new int[groupCount];
            }
            
            // === 组数据快照 ===
            groupSort.CopyTo(TickModel.Groups,0);
            TickModel.GroupCount = groupCount;
            
            for (var i = 0; i < groupCount; i++)
            {
                var group = groupSort[i];

                var entities = Model.GroupEntitySorts[group.GroupName];
                var entityCount = entities.Count;
                
                if (TickModel.GroupEntities[i] == null || TickModel.GroupEntities[i].Length < entityCount)
                    TickModel.GroupEntities[i] = new EntityRecord[Math.Max(entityCount, 4)];

                TickModel.GroupEntityCounts[i] = entityCount;
                entities.CopyTo(TickModel.GroupEntities[i], 0);
            }
        }
        private void TickRegular(float logicTime, float realTime)
        {
            for (var i = 0; i < TickModel.GroupCount; i++)
            {
                var entities = TickModel.GroupEntities[i];
                var count = TickModel.GroupEntityCounts[i];

                for (var j = 0; j < count; j++)
                {
                    var record = entities[j];
                    if (record.LifePhase != ELifePhase.Active) continue;
                    if (record.ShowPhase != EShowPhase.Show) continue;
                    record.EntityObject.Entity.OnUpdate(logicTime, realTime);
                }
            }
        }
    }
}