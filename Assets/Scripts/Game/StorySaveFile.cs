using System;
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
            var sandbox = Environment.GetEnvironmentVariable("ALS_STORY_SAVE_DIRECTORY");
            _path = Path.Combine(string.IsNullOrEmpty(sandbox) ? Application.persistentDataPath : sandbox, fileName);
        }

        public StorySave Load(string chapterId = null)
        {
            var json = File.Exists(_path) ? File.ReadAllText(_path) : null;
            return StorySaveSerializer.FromJson(json, chapterId);
        }

        public void Write(StorySave save)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            var temporary = _path + ".tmp";
            File.WriteAllText(temporary, StorySaveSerializer.ToJson(save));
            if (File.Exists(_path))
            {
                File.Replace(temporary, _path, null);
            }
            else
            {
                File.Move(temporary, _path);
            }
        }

        public void Delete()
        {
            File.Delete(_path);
        }
    }
}
