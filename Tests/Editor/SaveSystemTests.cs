using System;
using AkbarJahangir.MobileToolkit.Save;
using NUnit.Framework;

namespace AkbarJahangir.MobileToolkit.Tests
{
    public class SaveSystemTests
    {
        /// <summary>Tiny serializer for plain strings, so these tests check SaveSystem logic only.</summary>
        private sealed class StringSerializer : ISaveSerializer
        {
            public string Serialize<T>(T value) => value?.ToString();
            public T Deserialize<T>(string data)
            {
                if (data == "corrupt") throw new FormatException("Broken save file");
                return (T)(object)data;
            }
        }

        private MemorySaveStorage _storage;
        private SaveSystem _save;

        [SetUp]
        public void SetUp()
        {
            _storage = new MemorySaveStorage();
            _save = new SaveSystem(_storage, new StringSerializer());
        }

        [Test]
        public void Save_ThenLoad_ReturnsSameValue()
        {
            _save.Save("player", "Akbar");

            Assert.AreEqual("Akbar", _save.Load<string>("player"));
        }

        [Test]
        public void Load_MissingKey_ReturnsDefault()
        {
            Assert.AreEqual("none", _save.Load("missing", "none"));
        }

        [Test]
        public void Load_CorruptData_ReturnsDefaultAndRaisesEvent()
        {
            _storage.Write("player", "corrupt");
            string failedKey = null;
            _save.LoadFailed += (key, _) => failedKey = key;

            string value = _save.Load("player", "fallback");

            Assert.AreEqual("fallback", value);
            Assert.AreEqual("player", failedKey);
        }

        [Test]
        public void Delete_RemovesSave()
        {
            _save.Save("player", "Akbar");
            _save.Delete("player");

            Assert.IsFalse(_save.Has("player"));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("bad/name")]
        public void InvalidKey_Throws(string key)
        {
            Assert.Throws<ArgumentException>(() => _save.Save(key, "x"));
        }
    }
}
