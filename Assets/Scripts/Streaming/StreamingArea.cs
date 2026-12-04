using System;
using UnityEngine;

namespace ALS.Streaming
{
    [Serializable]
    public class StreamingArea
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private string _sceneName;

        [SerializeField]
        private Rect _bounds;

        [SerializeField]
        private TextAsset _vegetation;

        [SerializeField]
        private string[] _checkpointIds = Array.Empty<string>();

        public StreamingArea(string id, string sceneName, Rect bounds)
        {
            _id = id;
            _sceneName = sceneName;
            _bounds = bounds;
        }

        public string AreaId => _id;

        public string SceneName => _sceneName;

        public Rect Bounds => _bounds;

        public TextAsset Vegetation => _vegetation;

        public string[] CheckpointIds => _checkpointIds;

        public void Assign(TextAsset vegetation, string[] checkpointIds)
        {
            _vegetation = vegetation;
            _checkpointIds = checkpointIds;
        }

        public float SqrDistanceTo(Vector3 position)
        {
            var deltaX = Mathf.Max(Mathf.Max(_bounds.xMin - position.x, 0f), position.x - _bounds.xMax);
            var deltaZ = Mathf.Max(Mathf.Max(_bounds.yMin - position.z, 0f), position.z - _bounds.yMax);
            return (deltaX * deltaX) + (deltaZ * deltaZ);
        }
    }
}
