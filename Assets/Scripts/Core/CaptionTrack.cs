using System;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public class CaptionTrack
    {
        [SerializeField]
        private Caption[] _captions;

        public static CaptionTrack FromJson(string json)
        {
            var track = string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<CaptionTrack>(json);
            return track ?? new CaptionTrack();
        }

        public string TextAt(float seconds)
        {
            var count = _captions?.Length ?? 0;
            for (var index = 0; index < count; index++)
            {
                if (_captions[index].Covers(seconds))
                {
                    return _captions[index].Text;
                }
            }

            return string.Empty;
        }
    }
}
