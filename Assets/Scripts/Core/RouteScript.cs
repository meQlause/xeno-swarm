using System;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public class RouteScript
    {
        [SerializeField]
        private RouteStep[] _steps;

        public RouteStep[] Steps => _steps ?? Array.Empty<RouteStep>();

        public static RouteScript FromJson(string json)
        {
            var script = string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<RouteScript>(json);
            return script ?? new RouteScript();
        }
    }
}
