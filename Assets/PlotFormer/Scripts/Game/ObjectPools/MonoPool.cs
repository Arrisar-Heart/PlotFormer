using UnityEngine;
using PlotFormer.Game.Interfaces;

namespace PlotFormer.Game.ObjectPools
{
    public class MonoPool<T> : SimpleMonoPool<T> where T : MonoBehaviour, IPoolable
    {
        public MonoPool(T prefab, int defaultSize = 10, int maxSize = 10000) :
            base(prefab, defaultSize, maxSize)
        {
        }

        protected override void OnGetFromPool(T pooledObject)
        {
            base.OnGetFromPool(pooledObject);
            pooledObject?.OnGetFromPool();
        }

        protected override void OnReturnToPool(T pooledObject)
        {
            pooledObject?.OnReturnToPool();
            base.OnReturnToPool(pooledObject);
        }
    }
}