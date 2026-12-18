using System.Collections.Generic;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.Pooling
{
    /// <summary>
    /// Pools instances of prefabs. Add one to your scene, then call
    /// <c>PrefabPool.Instance.Spawn(prefab, position, rotation)</c> instead of Instantiate,
    /// and <c>Despawn(instance)</c> instead of Destroy.
    /// </summary>
    [AddComponentMenu("Mobile Toolkit/Prefab Pool")]
    public sealed class PrefabPool : MonoSingleton<PrefabPool>
    {
        [System.Serializable]
        private struct PrewarmEntry
        {
            public GameObject prefab;
            [Min(0)] public int count;
        }

        [SerializeField] private PrewarmEntry[] _prewarm = new PrewarmEntry[0];
        [SerializeField, Min(1)] private int _maxPerPrefab = 128;

        private readonly Dictionary<GameObject, ObjectPool<GameObject>> _pools = new Dictionary<GameObject, ObjectPool<GameObject>>();
        private readonly Dictionary<GameObject, ObjectPool<GameObject>> _owners = new Dictionary<GameObject, ObjectPool<GameObject>>();
        private readonly List<IPoolable> _poolableBuffer = new List<IPoolable>(8);

        protected override void OnSingletonAwake()
        {
            foreach (PrewarmEntry entry in _prewarm)
            {
                if (entry.prefab != null)
                {
                    GetPool(entry.prefab, entry.count);
                }
            }
        }

        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            ObjectPool<GameObject> pool = GetPool(prefab, 0);
            GameObject instance = pool.Get();
            Transform t = instance.transform;
            t.SetParent(parent, false);
            t.SetPositionAndRotation(position, rotation);
            instance.SetActive(true);

            instance.GetComponentsInChildren(true, _poolableBuffer);
            for (int i = 0; i < _poolableBuffer.Count; i++) _poolableBuffer[i].OnSpawned();
            return instance;
        }

        public T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
        {
            return Spawn(prefab.gameObject, position, rotation, parent).GetComponent<T>();
        }

        public void Despawn(GameObject instance)
        {
            if (instance == null) return;

            if (!_owners.TryGetValue(instance, out ObjectPool<GameObject> pool))
            {
                // Not made by this pool, so destroy it normally.
                Destroy(instance);
                return;
            }

            instance.GetComponentsInChildren(true, _poolableBuffer);
            for (int i = 0; i < _poolableBuffer.Count; i++) _poolableBuffer[i].OnDespawned();
            pool.Release(instance);
        }

        private ObjectPool<GameObject> GetPool(GameObject prefab, int prewarm)
        {
            if (_pools.TryGetValue(prefab, out ObjectPool<GameObject> existing)) return existing;

            var container = new GameObject($"[Pool] {prefab.name}").transform;
            container.SetParent(transform, false);

            ObjectPool<GameObject> pool = null;
            pool = new ObjectPool<GameObject>(
                create: () =>
                {
                    GameObject go = Instantiate(prefab, container);
                    go.name = prefab.name;
                    _owners[go] = pool;
                    return go;
                },
                onRelease: go =>
                {
                    go.SetActive(false);
                    go.transform.SetParent(container, false);
                },
                onDestroy: go =>
                {
                    _owners.Remove(go);
                    Destroy(go);
                },
                maxSize: _maxPerPrefab);

            _pools[prefab] = pool;

            // Prewarm after the pool exists, so every instance knows its owner.
            int count = Mathf.Min(prewarm, _maxPerPrefab);
            if (count > 0)
            {
                var warm = new List<GameObject>(count);
                for (int i = 0; i < count; i++) warm.Add(pool.Get());
                for (int i = 0; i < count; i++) pool.Release(warm[i]);
            }

            return pool;
        }
    }
}
