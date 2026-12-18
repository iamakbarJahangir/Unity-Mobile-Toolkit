using UnityEngine;
using UnityEngine.Events;

namespace AkbarJahangir.MobileToolkit.Events
{
    /// <summary>Hooks a <see cref="GameEvent"/> up to UnityEvents in the Inspector.</summary>
    [AddComponentMenu("Mobile Toolkit/Game Event Listener")]
    public sealed class GameEventListener : MonoBehaviour
    {
        [SerializeField] private GameEvent _event;
        [SerializeField] private UnityEvent _response = new UnityEvent();

        private void OnEnable() { if (_event != null) _event.Register(this); }
        private void OnDisable() { if (_event != null) _event.Unregister(this); }

        public void OnEventRaised() => _response.Invoke();
    }
}
