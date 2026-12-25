using System;
using System.Linq;
using System.Threading.Tasks;

namespace Framework.Core.Entity
{
    internal sealed class EntityControl : IEntityControl
    {
        private const string Tag = "Entity Control";
        
        // === 缓存参数 ===
        private EntityModel Model { get; } 
        
        // === 构造函数 ===
        public EntityControl(EntityModel model)
        {
            Model = model;
        }
        
        // === 控制逻辑 ===
        public async ValueTask ShowEntity(int entityID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(entityID, out var record) || record.LifePhase != ELifePhase.Active)
            {
                throw new InvalidOperationException($"[{Tag}]:Record not found or invalid.");
            }
            
            if (record.ShowPhase == EShowPhase.Hiding) await record.ShowTcs.Task;
            if (record.ShowPhase == EShowPhase.Showing) await record.ShowTcs.Task;
            if (record.ShowPhase == EShowPhase.Show) return;

            record.ShowPhase = EShowPhase.Showing;
            record.ShowTcs = new TaskCompletionSource<bool>();

            record.EntityObject.EntityShow();
            await record.EntityObject.Entity.OnShow();

            var childrenIDs = record.ChildrenIDs.ToArray();
            foreach (var childrenID in childrenIDs)
            {
                await ShowEntity(childrenID);
            }

            record.ShowPhase = EShowPhase.Show;
            record.ShowTcs.SetResult(true);
        }
        public async ValueTask HideEntity(int entityID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(entityID, out var record) || record.LifePhase != ELifePhase.Active)
            {
                throw new InvalidOperationException($"[{Tag}]:Record not found.");
            }

            if (record.ShowPhase == EShowPhase.Hiding) await record.ShowTcs.Task;
            if (record.ShowPhase == EShowPhase.Showing) await record.ShowTcs.Task;
            if (record.ShowPhase == EShowPhase.Hide) return;
            
            record.ShowPhase = EShowPhase.Hiding;
            record.ShowTcs = new TaskCompletionSource<bool>();
            
            var childrenIDs = record.ChildrenIDs.ToArray();
            foreach (var childrenID in childrenIDs)
            {
                await HideEntity(childrenID);
            }

            await record.EntityObject.Entity.OnHide();
            record.EntityObject.EntityHide();
            
            record.ShowPhase = EShowPhase.Hide;
            record.ShowTcs.SetResult(true);
        }
        public async ValueTask MountLogicEntity(int parentId, int childId)
        {
            var records = Model.Records;
            
            if (!records.TryGetValue(childId, out var child) || child.LifePhase != ELifePhase.Active)
            {
                throw new InvalidOperationException($"[{Tag}]:Record {childId} not found or invalid.");
            }

            if (!records.TryGetValue(parentId, out var parent) || parent.LifePhase != ELifePhase.Active)
            {
                throw new InvalidOperationException($"[{Tag}]:Parent {parentId} not found or invalid.");
            }
            
            if (WouldCreateCycle(parentId, childId))
            {
                throw new InvalidOperationException($"[{Tag}]:Setting parent {parentId} for child {childId} would create a cycle.");
            }
            
            if (child.ParentID == parentId && parent.ChildrenIDs.Contains(childId))
            {
                throw new InvalidOperationException($"[{Tag}]:Entity:{parentId} and Entity:{childId} have already established a parent-child relationship.");
            }
            
            //切断对象
            if (child.ParentID != -1)
            {
                if (!records.TryGetValue(child.ParentID, out var oldParent))
                {
                    throw new InvalidOperationException($"[{Tag}]:The original parent {child.ParentID} of the child  does not exist.");
                }
                
                oldParent.ChildrenIDs.Remove(childId);
            }
            
            parent.ChildrenIDs.Add(childId);
            child.ParentID = parentId;
            
            if (parent.ShowTcs != null) await parent.ShowTcs.Task;
            if (parent.ShowPhase == EShowPhase.Show)
            {
                await ShowEntity(childId);
                return;
            }
            if (parent.ShowPhase == EShowPhase.Hide)
            {
                await HideEntity(childId);
            }
        }
        
        // === 内联函数 ===
        private bool WouldCreateCycle(int parentId, int childId)
        {
            var records = Model.Records;
            var currentId = parentId;
            while (currentId != -1)
            {
                if (currentId == childId) return true;

                if (!records.TryGetValue(currentId, out var current) || current.LifePhase != ELifePhase.Active)
                {
                    throw new InvalidOperationException($"[{Tag}]:Record {currentId} not found while checking parent chain.");
                }

                currentId = current.ParentID;
            }
            
            return false;
        }
    }
}