using System.IO;
using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public class StorySaveFile
    {
        private readonly string _path;

        public StorySaveFile(string fileName)
        {
            _path = Path.Combine(Application.persistentDataPath, fileName);
        }

        public StorySave Load(string chapterId)
        {
            var json = File.Exists(_path) ? File.ReadAllText(_path) : null;
            return StorySaveSerializer.FromJson(json, chapterId);
        }

        public void Write(StorySave save)
        {
            File.WriteAllText(_path, StorySaveSerializer.ToJson(save));
        }

        public void Delete()
        {
            File.Delete(_path);
        }
    }
}
