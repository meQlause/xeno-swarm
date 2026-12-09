using System;
using ALS.Core;
using ALS.Enemies;
using ALS.Map;
using UnityEngine;

namespace ALS.Game
{
    [RequireComponent(typeof(BoxCollider))]
    public class ChapterZone : MonoBehaviour
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private EncounterData _encounter;

        [SerializeField]
        private Transform[] _spawnPoints;

        [SerializeField]
        private StoryEnemyKind[] _enemyKinds;

        [SerializeField]
        private Breakable[] _nests;

        [SerializeField]
        private bool _isExit;

        [SerializeField]
        private bool _recentresFlow;

        [SerializeField]
        private string _title;

        [SerializeField]
        private string _storyMessage;

        [SerializeField]
        private string[] _prerequisites = Array.Empty<string>();

        [SerializeField]
        private string _exitRequirement;

        [SerializeField]
        private string _exitCheckpoint;

        [SerializeField]
        private int _bossHealth;

        private BoxCollider _area;
        private bool[] _isSealed;
        private bool _isEncounterSpent;
        private bool _isInside;

        public event Action<ChapterZone> Entered;

        public string ZoneId => _id;

        public bool HasEncounter => _encounter != null;

        public bool IsExit => _isExit;

        public bool RecentresFlow => _recentresFlow;
        public string Title => _title;
        public string StoryMessage => _storyMessage;
        public string ExitRequirement => _exitRequirement;
        public string ExitCheckpoint => _exitCheckpoint;
        public int BossHealth => _bossHealth;
        public Vector3 BossSpawnPosition => _spawnPoints.Length > 0 ? _spawnPoints[0].position : transform.position;

        public void Restore(bool isCompleted)
        {
            _isEncounterSpent = isCompleted;
            _isInside = false;
        }

        public EncounterData TakeEncounter()
        {
            if (_encounter == null || _isEncounterSpent)
            {
                return null;
            }

            _isEncounterSpent = true;
            return _encounter;
        }

        public bool TrySpawnPoint(int index, out Vector3 position, out StoryEnemyKind enemy)
        {
            for (var slot = 0; slot < _isSealed.Length; slot++)
            {
                _isSealed[slot] = slot < _nests.Length && _nests[slot] != null && _nests[slot].IsFinished;
            }

            var open = SpawnSlots.Pick(index, _isSealed);
            position = open < 0 ? default : _spawnPoints[open].position;
            enemy = _enemyKinds is { Length: > 0 } ? _enemyKinds[index % _enemyKinds.Length] : StoryEnemyKind.Crawler;
            return open >= 0;
        }

        public bool CanEnter(StoryProgress progress)
        {
            foreach (var prerequisite in _prerequisites)
            {
                if (!progress.IsCompleted(prerequisite))
                {
                    return false;
                }
            }

            return true;
        }

        public void Tick(Vector3 playerPosition, bool available = true)
        {
            var local = transform.InverseTransformPoint(playerPosition) - _area.center;
            var half = _area.size * 0.5f;
            var isInside = available && Mathf.Abs(local.x) <= half.x && Mathf.Abs(local.z) <= half.z;
            if (isInside && !_isInside)
            {
                Entered?.Invoke(this);
            }

            _isInside = isInside;
        }

        private void Awake()
        {
            _area = GetComponent<BoxCollider>();
            _isSealed = new bool[_spawnPoints.Length];
        }
    }
}
