using System;
using ALS.Atmosphere;
using ALS.Core;
using ALS.Enemies;
using ALS.Navigation;
using ALS.Player;
using ALS.Streaming;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class ChapterDirector : MonoBehaviour
    {
        [SerializeField]
        private string _chapterId = "ch1";

        [SerializeField]
        private string _saveFileName = "story_save.json";

        [SerializeField]
        private ChapterZone[] _zones;

        [SerializeField]
        private Checkpoint[] _checkpoints;

        [SerializeField]
        private PlayerRespawn _player;

        [SerializeField]
        private ZoneStreamer _streamer;

        [SerializeField]
        private VegetationRenderer _vegetation;

        [SerializeField]
        private string _completeMessage = "Ch1 complete";

        private FlowFieldService _flow;
        private BurrowSpawner _spawner;
        private EncounterTracker _encounters;
        private StreamedArrival _arrival;
        private BannerView _banner;
        private StorySaveFile _file;
        private StoryProgress _progress;
        private CheckpointTrack _track;
        private string _bannerText;
        private Vector3 _startPosition;

        public event Action Respawned;

        public event Action CheckpointReached;

        public StoryProgress Progress => _progress;

        public void Bind(FlowFieldService flow, BurrowSpawner spawner, BannerView banner, string bannerText)
        {
            _flow = flow;
            _spawner = spawner;
            _encounters = new EncounterTracker(spawner, zone => _progress.Complete(zone.ZoneId));
            _banner = banner;
            _bannerText = bannerText;
            _startPosition = _player.transform.position;
            BindStreaming();
            LoadProgress();
            foreach (var zone in _zones)
            {
                zone.Entered += OnZoneEntered;
            }

            foreach (var checkpoint in _checkpoints)
            {
                checkpoint.Reached += OnCheckpointReached;
            }
        }

        public void SaveProgress()
        {
            _file.Write(_progress.ToSave(_chapterId, _track.Current));
        }

        public void RespawnPlayer()
        {
            _spawner.ReleaseAll();
            _encounters.Clear();
            RestoreZones();
            Arrive();
        }

        private void BindStreaming()
        {
            if (_streamer != null)
            {
                new StreamingWiring(_streamer, _vegetation).Bind(_player.transform);
                _arrival = new StreamedArrival(_streamer, ScreenFade.Create());
            }
        }

        private void Arrive()
        {
            if (_arrival == null)
            {
                PlacePlayer();
                return;
            }

            StartCoroutine(_arrival.Run(_track.Current, RespawnPoint(), PlacePlayer));
        }

        [ContextMenu("Clear story save")]
        private void ClearSave()
        {
            new StorySaveFile(_saveFileName).Delete();
        }

        private void LoadProgress()
        {
            _file = new StorySaveFile(_saveFileName);
            var save = _file.Load(_chapterId);
            _progress = new StoryProgress(save);
            _track = new CheckpointTrack(Array.ConvertAll(_checkpoints, checkpoint => checkpoint.CheckpointId));
            if (save != null)
            {
                _track.Restore(save.CheckpointId);
            }

            RestoreZones();
            if (_arrival != null || _track.Current != null)
            {
                Arrive();
            }
        }

        private void PlacePlayer()
        {
            var point = RespawnPoint();
            _flow.Recentre(point);
            _player.Respawn(point);
            Respawned?.Invoke();
        }

        private void RestoreZones()
        {
            foreach (var zone in _zones)
            {
                zone.Restore(_progress.IsCompleted(zone.ZoneId));
            }
        }

        private Vector3 RespawnPoint()
        {
            var found = Array.Find(_checkpoints, checkpoint => checkpoint.CheckpointId == _track.Current);
            return found != null ? found.RespawnPosition : _startPosition;
        }

        private void Update()
        {
            var position = _player.transform.position;
            foreach (var zone in _zones)
            {
                zone.Tick(position);
            }

            foreach (var checkpoint in _checkpoints)
            {
                checkpoint.Tick(position);
            }

            _encounters.Tick(Time.deltaTime);
        }

        private void OnCheckpointReached(Checkpoint checkpoint)
        {
            if (!_track.TryReach(checkpoint.CheckpointId))
            {
                return;
            }

            _player.Refill();
            _banner.Show(_bannerText);
            SaveProgress();
            CheckpointReached?.Invoke();
        }

        private void OnZoneEntered(ChapterZone zone)
        {
            if (zone.RecentresFlow)
            {
                _flow.Recentre(zone.transform.position);
            }

            if (zone.IsExit)
            {
                Debug.Log(_completeMessage);
            }

            _encounters.Begin(zone);
        }
    }
}
