using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.Save
{
    /// <summary>Where save data is physically stored. Swap it out for tests or cloud saves.</summary>
    public interface ISaveStorage
    {
        bool Exists(string key);
        string Read(string key);
        void Write(string key, string data);
        void Delete(string key);
    }

    /// <summary>
    /// Saves JSON files in <see cref="Application.persistentDataPath"/>.
    /// Writes to a temp file first, so a crash mid-save never corrupts the old save.
    /// </summary>
    public sealed class FileSaveStorage : ISaveStorage
    {
        private readonly string _folder;

        public FileSaveStorage(string folder = null)
        {
            _folder = folder ?? Path.Combine(Application.persistentDataPath, "saves");
            Directory.CreateDirectory(_folder);
        }

        private string PathFor(string key) => Path.Combine(_folder, key + ".json");

        public bool Exists(string key) => File.Exists(PathFor(key));

        public string Read(string key) => File.ReadAllText(PathFor(key), Encoding.UTF8);

        public void Write(string key, string data)
        {
            string path = PathFor(key);
            string temp = path + ".tmp";
            File.WriteAllText(temp, data, Encoding.UTF8);
            if (File.Exists(path)) File.Delete(path);
            File.Move(temp, path);
        }

        public void Delete(string key)
        {
            string path = PathFor(key);
            if (File.Exists(path)) File.Delete(path);
        }
    }

    /// <summary>Keeps saves in memory only. Used by unit tests and editor previews.</summary>
    public sealed class MemorySaveStorage : ISaveStorage
    {
        private readonly Dictionary<string, string> _data = new Dictionary<string, string>();
        public bool Exists(string key) => _data.ContainsKey(key);
        public string Read(string key) => _data[key];
        public void Write(string key, string data) => _data[key] = data;
        public void Delete(string key) => _data.Remove(key);
    }

    /// <summary>Turns objects into text and back. The default uses Unity's JsonUtility.</summary>
    public interface ISaveSerializer
    {
        string Serialize<T>(T value);
        T Deserialize<T>(string data);
    }

    public sealed class JsonUtilitySerializer : ISaveSerializer
    {
        private readonly bool _pretty;
        public JsonUtilitySerializer(bool pretty = false) { _pretty = pretty; }
        public string Serialize<T>(T value) => JsonUtility.ToJson(value, _pretty);
        public T Deserialize<T>(string data) => JsonUtility.FromJson<T>(data);
    }

    /// <summary>
    /// Simple, typed save system:
    /// <code>
    /// var save = new SaveSystem();
    /// save.Save("player", playerData);
    /// var data = save.Load("player", new PlayerData());
    /// </code>
    /// </summary>
    public sealed class SaveSystem
    {
        private readonly ISaveStorage _storage;
        private readonly ISaveSerializer _serializer;

        /// <summary>Raised when a save file cannot be read. The default value is returned instead.</summary>
        public event Action<string, Exception> LoadFailed;

        public SaveSystem() : this(new FileSaveStorage(), new JsonUtilitySerializer()) { }

        public SaveSystem(ISaveStorage storage, ISaveSerializer serializer)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
            _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        }

        public bool Has(string key)
        {
            ValidateKey(key);
            return _storage.Exists(key);
        }

        public void Save<T>(string key, T value)
        {
            ValidateKey(key);
            _storage.Write(key, _serializer.Serialize(value));
        }

        /// <summary>Loads a value, or returns <paramref name="defaultValue"/> if it is missing or broken.</summary>
        public T Load<T>(string key, T defaultValue = default)
        {
            ValidateKey(key);
            if (!_storage.Exists(key)) return defaultValue;

            try
            {
                T value = _serializer.Deserialize<T>(_storage.Read(key));
                return value == null ? defaultValue : value;
            }
            catch (Exception e)
            {
                LoadFailed?.Invoke(key, e);
                return defaultValue;
            }
        }

        public void Delete(string key)
        {
            ValidateKey(key);
            _storage.Delete(key);
        }

        private static void ValidateKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Save key cannot be empty.", nameof(key));
            if (key.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new ArgumentException($"Save key '{key}' contains characters that are not allowed in file names.", nameof(key));
        }
    }
}
