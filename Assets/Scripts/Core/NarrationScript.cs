using System;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public class NarrationScript
    {
        [SerializeField]
        private NarrationBeat[] _beats;

        public static NarrationScript FromJson(string json)
        {
            var script = string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<NarrationScript>(json);
            return script ?? new NarrationScript();
        }

        public bool TryFind(string zoneId, out NarrationBeat beat)
        {
            beat = _beats == null ? null : Array.Find(_beats, entry => entry.Zone == zoneId);
            return beat != null;
        }
    }
}
