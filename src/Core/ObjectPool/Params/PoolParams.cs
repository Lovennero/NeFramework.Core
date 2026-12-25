namespace Framework.Core.ObjectPool
{
    public readonly struct PoolParams
    {
        public readonly int MinSize;
        public readonly int MaxSize;
        public readonly float IdleTimeout;
        public readonly float EvictTimeout;

        public PoolParams(int minSize, int maxSize, float idleTimeout, float evictTimeout)
        {
            MinSize = minSize;
            MaxSize = maxSize;
            IdleTimeout = idleTimeout;
            EvictTimeout = evictTimeout;
        }

        public bool Valid(out string error)
        {
            error = null;
            if (MinSize < 0)
            {
                error = "MinSize is less than 0";
                return false;
            }
            if (MaxSize < 1)
            {
                error = "MaxSize is less than 1";
                return false;
            }
            if (MinSize > MaxSize)
            {
                error = "MinSize is greater than MaxSize";
                return false;
            }

            if (IdleTimeout < 0)
            {
                error = "IdleTimeout is less than 0";
                return false;
            }
            if (EvictTimeout < 0)
            {
                error = "EvictTimeout is less than 0";
                return false;
            }
            return true;
        }
    }
}
