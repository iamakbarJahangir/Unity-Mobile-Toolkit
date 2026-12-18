using System.Collections.Generic;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.Events
{
    /// <summary>
    /// A ScriptableObject event channel. Create one per event (e.g. "LevelCompleted"),
    /// raise it from gameplay code and listen to it from UI, audio or analytics,
    /// without those systems knowing about each other.
    /// </summary>
    [CreateAssetMenu(menuName = "Mobile Toolkit/Game Event", fileName = "NewGameEvent")]
    public sealed class GameEvent : ScriptableObject
    {
        private readonly List<GameEventListener> _listeners = new List<GameEventListener>();
        private event System.Action CodeListeners;

        public void Raise()
        {
            // Loop backwards so listeners can unregister themselves while handling the event.
            for (int i = _listeners.Count - 1; i >= 0; i--)
            {
                _listeners[i].OnEventRaised();
            }
            CodeListeners?.Invoke();
        }

        public void Register(GameEventListener listener)
        {
            if (!_listeners.Contains(listener)) _listeners.Add(listener);
        }

        public void Unregister(GameEventListener listener) => _listeners.Remove(listener);

        /// <summary>Subscribe from code. Remember to unsubscribe in OnDisable.</summary>
        public void AddListener(System.Action callback) => CodeListeners += callback;
        public void RemoveListener(System.Action callback) => CodeListeners -= callback;
    }
}
