using System;

namespace Framework.Core.ObjectPool
{
    public class WorldTickModel
    {
        public PoolRecord[] Pools = Array.Empty<PoolRecord>();
        public int PoolCount;
    }
}