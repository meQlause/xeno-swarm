using System;
using System.Collections.Generic;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public class StorySave
    {
        [SerializeField]
        private string _chapterId;

        [SerializeField]
        private string _checkpointId;

        [SerializeField]
        private List<string> _completed;

        public StorySave(string chapterId, string checkpointId, IEnumerable<string> completed)
        {
            _chapterId = chapterId;
            _checkpointId = checkpointId;
            _completed = new List<string>(completed);
        }

        public string ChapterId => _chapterId;

        public string CheckpointId => _checkpointId;

        public IReadOnlyList<string> Completed => _completed;
    }
}
