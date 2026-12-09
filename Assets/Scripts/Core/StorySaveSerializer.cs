using System;
using UnityEngine;

namespace ALS.Core
{
    public static class StorySaveSerializer
    {
        public static string ToJson(StorySave save)
        {
            return JsonUtility.ToJson(save);
        }

        public static StorySave FromJson(string json, string chapterId)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                var save = JsonUtility.FromJson<StorySave>(json);
                return save != null && (chapterId == null || save.ChapterId == chapterId) ? save : null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
