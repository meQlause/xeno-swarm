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
        private string _chapterTitle;

        [SerializeField]
        private string _saveFileName = StoryCampaign.SaveName;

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

        private FlowFieldService _flow;
        private BurrowSpawner _spawner;
        private EncounterTracker _encounters;
        private ChapterCampaignFlow _campaign;
        private ChapterArrival _arrival;
        private BannerView _banner;
        private ChapterSaver _saver;
        private CheckpointSignals _signals;
        private Vector3 _startPosition;
        private ChapterEnvironment _environment;

        public event Action Respawned;
        public event Action CheckpointReached;

        public StoryProgress Progress => _saver?.Progress;

        public StoryRoute Route => _campaign?.Route;
        public CheckpointTrack Track => _saver.Track;
        public ChapterZone[] Zones => _zones;
        public string ChapterId => _chapterId;
        public Checkpoint[] Checkpoints => _checkpoints;
        private Vector3 RespawnPoint => ChapterCampaignFlow.RespawnPoint(_checkpoints, Track.Current, _startPosition);

        public void Bind(SkillWorld world, FlowFieldService flow, BannerView banner, CheckpointFeel feel)
        {
            _flow = flow;
            _spawner = world.Burrows;
            _campaign = new ChapterCampaignFlow(_chapterId, banner, world, _player.gameObject);
            _banner = banner;
            _startPosition = _player.transform.position;
            _arrival = new ChapterArrival(this, _player, flow);
            _arrival.BindStreaming(_streamer, _vegetation);
            LoadProgress();
            _signals = new CheckpointSignals(feel, banner);
            _signals.Light(_checkpoints, Track);
            _encounters = new EncounterTracker(_spawner, Progress);
            _encounters.HalfPassed += _signals.AnnounceHalfway;
            Respawned += () => _campaign.Arrive(true);
            _encounters.Spawned += _campaign.Spotted;
            _campaign.Bind(_saver, _zones);
            _campaign.Arrive(!_arrival.IsStreamed);
            _environment = new ChapterEnvironment(transform.parent, _player.GetComponent<PlayerController>());
            _environment.Bind(_saver, banner);

            foreach (var zone in _zones)
            {
                zone.Entered += OnZoneEntered;
            }

            foreach (var checkpoint in _checkpoints)
            {
                checkpoint.Reached += OnCheckpointReached;
            }
        }

        public void SaveProgress() => _saver.SaveCheckpoint();

        public void Autosave() => _campaign?.Autosave();

        public void RespawnPlayer()
        {
            _spawner.ReleaseAll();
            _encounters.Clear();
            _campaign.ResetEncounter();
            _environment.Reset();
            ChapterCampaignFlow.Restore(_zones, Progress);
            Arrive();
        }

        private void Arrive() => _arrival.Begin(Track.Current, RespawnPoint, AnnounceArrival);

        [ContextMenu("Clear story save")]
        private void ClearSave() => new StorySaveFile(_saveFileName).Delete();

        private void LoadProgress()
        {
            var ids = Array.ConvertAll(_checkpoints, checkpoint => checkpoint.CheckpointId);
            _saver = new ChapterSaver(new StorySaveFile(_saveFileName), _chapterId, ids);
            ChapterCampaignFlow.Restore(_zones, Progress);
            if (_arrival.IsStreamed || Track.Current != null)
            {
                Arrive();
            }
        }

        private void AnnounceArrival()
        {
            if (Track.Current != null)
            {
                FaceObjective();
            }
            else if (!string.IsNullOrEmpty(_chapterTitle))
            {
                _banner.Show(_chapterTitle);
            }

            Respawned?.Invoke();
        }

        private void FaceObjective()
        {
            if (ChapterObjective.TryFind(this, null, _player.transform.position, out var target))
            {
                _player.Face(target);
            }
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
            {
                Autosave();
            }
        }

        private void Update()
        {
            if (_arrival.IsPending)
            {
                return;
            }

            var position = _player.transform.position;
            foreach (var zone in _zones)
            {
                zone.Tick(position, zone.CanEnter(Progress));
            }

            foreach (var checkpoint in _checkpoints)
            {
                checkpoint.Tick(position);
            }

            _environment.Tick(position, Time.deltaTime);
            _encounters.Tick(Time.deltaTime);
            _campaign.Tick();
        }

        private void OnCheckpointReached(Checkpoint checkpoint)
        {
            if (!Track.TryReach(checkpoint.CheckpointId))
            {
                return;
            }

            _signals.Announce(checkpoint);
            SaveProgress();
            CheckpointReached?.Invoke();
        }

        private void OnZoneEntered(ChapterZone zone)
        {
            if (zone.RecentresFlow)
            {
                _flow.Recentre(zone.transform.position);
            }

            _campaign.Enter(zone);
            _encounters.Begin(zone);
        }
    }
}
