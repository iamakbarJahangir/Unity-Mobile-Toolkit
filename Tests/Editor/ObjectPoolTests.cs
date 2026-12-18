using System;
using AkbarJahangir.MobileToolkit.Pooling;
using NUnit.Framework;

namespace AkbarJahangir.MobileToolkit.Tests
{
    public class ObjectPoolTests
    {
        private sealed class Item { public bool Active; }

        [Test]
        public void Get_WhenEmpty_CreatesNewItem()
        {
            int created = 0;
            var pool = new ObjectPool<Item>(() => { created++; return new Item(); });

            Item item = pool.Get();

            Assert.IsNotNull(item);
            Assert.AreEqual(1, created);
            Assert.AreEqual(1, pool.CountActive);
        }

        [Test]
        public void Prewarm_CreatesItemsUpFront()
        {
            var pool = new ObjectPool<Item>(() => new Item(), prewarm: 5);

            Assert.AreEqual(5, pool.CountInactive);
            Assert.AreEqual(0, pool.CountActive);
        }

        [Test]
        public void Release_ThenGet_ReusesSameItem()
        {
            var pool = new ObjectPool<Item>(() => new Item());
            Item first = pool.Get();
            pool.Release(first);

            Item second = pool.Get();

            Assert.AreSame(first, second);
            Assert.AreEqual(1, pool.CountAll);
        }

        [Test]
        public void Callbacks_RunOnGetAndRelease()
        {
            var pool = new ObjectPool<Item>(
                () => new Item(),
                onGet: i => i.Active = true,
                onRelease: i => i.Active = false);

            Item item = pool.Get();
            Assert.IsTrue(item.Active);

            pool.Release(item);
            Assert.IsFalse(item.Active);
        }

        [Test]
        public void Release_Twice_Throws()
        {
            var pool = new ObjectPool<Item>(() => new Item());
            Item item = pool.Get();
            pool.Release(item);

            Assert.Throws<InvalidOperationException>(() => pool.Release(item));
        }

        [Test]
        public void Release_WhenFull_DestroysExtraItems()
        {
            int destroyed = 0;
            var pool = new ObjectPool<Item>(() => new Item(), onDestroy: _ => destroyed++, maxSize: 2);
            Item a = pool.Get(), b = pool.Get(), c = pool.Get();

            pool.Release(a);
            pool.Release(b);
            pool.Release(c);

            Assert.AreEqual(2, pool.CountInactive);
            Assert.AreEqual(1, destroyed);
        }

        [Test]
        public void ReleaseAll_ReturnsEveryActiveItem()
        {
            var pool = new ObjectPool<Item>(() => new Item());
            pool.Get(); pool.Get(); pool.Get();

            pool.ReleaseAll();

            Assert.AreEqual(0, pool.CountActive);
            Assert.AreEqual(3, pool.CountInactive);
        }

        [Test]
        public void Constructor_WithNullFactory_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ObjectPool<Item>(null));
        }
    }
}
