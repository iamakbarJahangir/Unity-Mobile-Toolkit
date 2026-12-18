using System;
using System.Collections.Generic;

namespace AkbarJahangir.MobileToolkit.Pooling
{
    /// <summary>
    /// A fast, allocation-free pool for any C# object.
    /// Use it for bullets, particles, UI items or plain data objects
    /// so the garbage collector does not cause frame drops on phones.
    /// </summary>
    public sealed class ObjectPool<T> where T : class
    {
        private readonly Stack<T> _inactive;
        private readonly HashSet<T> _active;
        private readonly Func<T> _create;
        private readonly Action<T> _onGet;
        private readonly Action<T> _onRelease;
        private readonly Action<T> _onDestroy;
        private readonly int _maxSize;

        /// <param name="create">Creates a new item when the pool is empty.</param>
        /// <param name="onGet">Called when an item is taken from the pool.</param>
        /// <param name="onRelease">Called when an item goes back to the pool.</param>
        /// <param name="onDestroy">Called when an item is thrown away because the pool is full.</param>
        /// <param name="prewarm">How many items to create up front.</param>
        /// <param name="maxSize">The most inactive items the pool keeps.</param>
        public ObjectPool(
            Func<T> create,
            Action<T> onGet = null,
            Action<T> onRelease = null,
            Action<T> onDestroy = null,
            int prewarm = 0,
            int maxSize = 256)
        {
            if (create == null) throw new ArgumentNullException(nameof(create));
            if (maxSize < 1) throw new ArgumentOutOfRangeException(nameof(maxSize), "maxSize must be at least 1.");
            if (prewarm < 0 || prewarm > maxSize) throw new ArgumentOutOfRangeException(nameof(prewarm));

            _create = create;
            _onGet = onGet;
            _onRelease = onRelease;
            _onDestroy = onDestroy;
            _maxSize = maxSize;
            _inactive = new Stack<T>(prewarm > 0 ? prewarm : 16);
            _active = new HashSet<T>();

            for (int i = 0; i < prewarm; i++)
            {
                T item = _create();
                _onRelease?.Invoke(item);
                _inactive.Push(item);
            }
        }

        /// <summary>Items waiting in the pool.</summary>
        public int CountInactive => _inactive.Count;

        /// <summary>Items currently in use.</summary>
        public int CountActive => _active.Count;

        /// <summary>Every item the pool knows about.</summary>
        public int CountAll => _inactive.Count + _active.Count;

        public T Get()
        {
            T item = _inactive.Count > 0 ? _inactive.Pop() : _create();
            _active.Add(item);
            _onGet?.Invoke(item);
            return item;
        }

        public void Release(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (!_active.Remove(item))
            {
                throw new InvalidOperationException("This item is not active in this pool. It was released twice or came from somewhere else.");
            }

            _onRelease?.Invoke(item);

            if (_inactive.Count < _maxSize)
            {
                _inactive.Push(item);
            }
            else
            {
                _onDestroy?.Invoke(item);
            }
        }

        /// <summary>Returns every active item to the pool, e.g. when a level restarts.</summary>
        public void ReleaseAll()
        {
            if (_active.Count == 0) return;
            var snapshot = new List<T>(_active);
            foreach (T item in snapshot)
            {
                Release(item);
            }
        }

        /// <summary>Destroys every inactive item and empties the pool.</summary>
        public void Clear()
        {
            while (_inactive.Count > 0)
            {
                _onDestroy?.Invoke(_inactive.Pop());
            }
        }
    }
}
