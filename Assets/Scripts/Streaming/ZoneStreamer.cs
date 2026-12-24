using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Streaming
{
    public class ZoneStreamer : MonoBehaviour
    {
        [SerializeField]
        private ChapterLayout _layout;

        private StreamingPlan _plan;
        private Transform _player;
        private bool[] _loaded;
        private AsyncOperation _operation;
        private WaitUntil _settled;
        private int _pendingArea;
        private bool _isPendingLoad;
        private int _current = -1;
        private bool _isPinned;
        private RetryBackoff _backoff;
        private int _workTotal;

        public event Action<int> AreaLoaded;

        public event Action<int> AreaUnloaded;

        public ChapterLayout Layout => _layout;

        public WaitUntil Settled => _settled;

        public float Progress
        {
            get
            {
                if (_backoff.IsGivenUp)
                {
                    return 1f;
                }

                var current = _operation != null ? _operation.progress : 0f;
                return WorkProgress.Done(_workTotal, _plan.CountPending(_current, _loaded), current);
            }
        }

        public bool IsSettled =>
            _plan != null
            && (_backoff.IsGivenUp || (_operation == null && !_plan.TryNext(_current, _loaded, out _, out _)));

        public void Bind(Transform player)
        {
            _player = player;
            _plan = new StreamingPlan(_layout.Behind, _layout.Ahead);
            _backoff = new RetryBackoff(_layout.RetryDelaySeconds, _layout.MaxLoadTries);
            _loaded = new bool[_layout.Count];
            _settled = new WaitUntil(() => IsSettled);
            _current = _layout.AreaAt(player.position, -1);
            for (var index = 0; index < _loaded.Length; index++)
            {
                MarkAlreadyOpen(index);
            }
        }

        public void Focus(string checkpointId, Vector3 fallbackPosition)
        {
            var area = _layout.AreaOfCheckpoint(checkpointId);
            _current = area >= 0 ? area : _layout.AreaAt(fallbackPosition, _current);
            _isPinned = true;
            _workTotal = _plan.CountPending(_current, _loaded);
        }

        public void Follow()
        {
            _isPinned = false;
        }

        private void MarkAlreadyOpen(int index)
        {
            if (SceneManager.GetSceneByName(_layout.Area(index).SceneName).isLoaded)
            {
                _loaded[index] = true;
                AreaLoaded?.Invoke(index);
            }
        }

        private void Update()
        {
            if (_plan == null)
            {
                return;
            }

            if (!_isPinned)
            {
                _current = _layout.AreaAt(_player.position, _current);
            }

            if (_operation != null && !FinishOperation())
            {
                return;
            }

            if (
                _backoff.IsReady(Time.unscaledTime)
                && _plan.TryNext(_current, _loaded, out _pendingArea, out _isPendingLoad)
            )
            {
                StartOperation();
            }
        }

        private bool FinishOperation()
        {
            if (!_operation.isDone)
            {
                return false;
            }

            _operation = null;
            _backoff.Succeed();
            _loaded[_pendingArea] = _isPendingLoad;
            if (_isPendingLoad)
            {
                AreaLoaded?.Invoke(_pendingArea);
            }
            else
            {
                AreaUnloaded?.Invoke(_pendingArea);
            }

            return true;
        }

        private void StartOperation()
        {
            var sceneName = _layout.Area(_pendingArea).SceneName;
            _operation = _isPendingLoad
                ? SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive)
                : SceneManager.UnloadSceneAsync(sceneName);
            if (_operation == null)
            {
                RegisterFailure();
            }
        }

        private void RegisterFailure()
        {
            _backoff.Fail(Time.unscaledTime);
            if (_backoff.IsGivenUp)
            {
                Debug.LogError("Streaming gave up loading an area scene, check Build Settings", this);
            }
        }
    }
}
