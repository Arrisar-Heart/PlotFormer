using PlotFormer.Game.Interfaces;

namespace PlotFormer.Game.ObjectPools
{
    public class CommonPool<T> : PoolBase<T> where T : class, IPoolable, new()
    {
        public CommonPool(int defaultSize = 10, int maxSize = 10000) : base(defaultSize, maxSize) { }

        protected override T CreatePooledObject() => new();

        protected override void OnGetFromPool(T pooledObject) => pooledObject?.OnGetFromPool();

        protected override void OnReturnToPool(T pooledObject) => pooledObject?.OnReturnToPool();

        protected override void OnDestroyPooledObject(T pooledObject) { }
    }
}