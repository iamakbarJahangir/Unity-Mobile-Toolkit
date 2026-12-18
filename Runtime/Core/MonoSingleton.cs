using UnityEngine;

namespace AkbarJahangir.MobileToolkit
{
    /// <summary>
    /// Base class for scene managers that should exist only once.
    /// The first instance wins; any duplicate destroys itself.
    /// </summary>
    public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        [SerializeField, Tooltip("Keep this object alive when a new scene loads.")]
        private bool _dontDestroyOnLoad = true;

        public static T Instance { get; private set; }

        public static bool HasInstance => Instance != null;

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = (T)this;

            if (_dontDestroyOnLoad)
            {
                transform.SetParent(null);
                DontDestroyOnLoad(gameObject);
            }

            OnSingletonAwake();
        }

        /// <summary>Called once, only on the instance that survives.</summary>
        protected virtual void OnSingletonAwake() { }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
