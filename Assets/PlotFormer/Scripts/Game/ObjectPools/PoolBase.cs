using UnityEngine.Pool;

namespace PlotFormer.Game.ObjectPools
{
    public abstract class PoolBase<T> where T : class
    {
        protected readonly ObjectPool<T> Pool;

        protected PoolBase(int defaultSize = 10, int maxSize = 10000)
        {
            if (defaultSize < 0) throw new System.ArgumentOutOfRangeException(nameof(defaultSize));

            if (maxSize < 1) throw new System.ArgumentOutOfRangeException(nameof(maxSize));

            Pool = new ObjectPool<T>(
                CreatePooledObject,
                OnGetFromPool,
                OnReturnToPool,
                OnDestroyPooledObject,
                true,
                defaultSize,
                maxSize);
        }

        protected abstract T CreatePooledObject();
        protected abstract void OnGetFromPool(T pooledObject);
        protected abstract void OnReturnToPool(T pooledObject);
        protected abstract void OnDestroyPooledObject(T pooledObject);

        public T Get() => Pool.Get();

        public void Release(T obj)
        {
            if (obj != null) Pool.Release(obj);
        }

        public void Clear() => Pool.Clear();

        public int CountAll => Pool.CountAll;
        public int CountActive => Pool.CountActive;
        public int CountInactive => Pool.CountInactive;
    }
}