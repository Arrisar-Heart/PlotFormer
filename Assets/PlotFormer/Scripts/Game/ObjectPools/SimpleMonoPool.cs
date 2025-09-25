using UnityEngine;

namespace PlotFormer.Game.ObjectPools
{
    public class SimpleMonoPool<T> : PoolBase<T> where T : MonoBehaviour
    {
        protected readonly T Prefab;

        public SimpleMonoPool(T prefab, int defaultSize = 10, int maxSize = 10000) : base(defaultSize, maxSize)
        {
            if (!prefab) throw new System.ArgumentNullException(nameof(prefab));

            Prefab = prefab;
        }

        protected override T CreatePooledObject() => Prefab ? Object.Instantiate(Prefab) : null;

        protected override void OnGetFromPool(T pooledObject) => pooledObject?.gameObject.SetActive(true);

        protected override void OnReturnToPool(T pooledObject) => pooledObject?.gameObject.SetActive(false);

        protected override void OnDestroyPooledObject(T pooledObject)
        {
            if (pooledObject) Object.Destroy(pooledObject.gameObject);
        }
    }
}