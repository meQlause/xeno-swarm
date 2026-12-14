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
        private StreamedArrival _arrival;
        private BannerView _banner;
        private StorySaveFile _file;
        private StoryProgress _progress;
        private CheckpointTrack _track;
        private string _bannerText;
        private Vector3 _startPosition;
        private ChapterEnvironment _environment;

        public event Action Respawned;
        public event Action CheckpointReached;

        public StoryProgress Progress => _progress;

        public StoryRoute Route => _campaign?.Route;
        public CheckpointTrack Track => _track;
        public ChapterZone[] Zones => _zones;
        public string ChapterId => _chapterId;
        public Checkpoint[] Checkpoints => _checkpoints;
        private Vector3 RespawnPoint => ChapterCampaignFlow.RespawnPoint(_checkpoints, _track.Current, _startPosition);

        public void Bind(SkillWorld world, FlowFieldService flow, BannerView banner, string bannerText)
        {
            _flow = flow;
            _spawner = world.Burrows;
            _encounters = new EncounterTracker(_spawner, zone => _progress.Complete(zone.ZoneId));
            _campaign = new ChapterCampaignFlow(_chapterId, banner, world, _player.gameObject);
            _banner = banner;
            _bannerText = bannerText;
            _startPosition = _player.transform.position;
            BindStreaming();
            LoadProgress();
            Respawned += () => _campaign.Arrive(true);
            _encounters.Spawned += _campaign.Spotted;
            _campaign.Bind(_progress, _zones, _file.Load(_chapterId) == null);
            _campaign.Arrive(_arrival == null);
            _environment = new ChapterEnvironment(transform.parent, _player.GetComponent<PlayerController>());
            _environment.Bind(_progress, banner);

            foreach (var zone in _zones)
            {
                zone.Entered += OnZoneEntered;
            }

            foreach (var checkpoint in _checkpoints)
            {
                checkpoint.Reached += OnCheckpointReached;
            }
        }

        public void SaveProgress() => _file.Write(_progress.ToSave(_chapterId, _track.Current));

        public void RespawnPlayer()
        {
            _spawner.ReleaseAll();
            _encounters.Clear();
            _campaign.ResetEncounter();
            _environment.Reset();
            ChapterCampaignFlow.Restore(_zones, _progress);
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

            StartCoroutine(_arrival.Run(_track.Current, RespawnPoint, PlacePlayer));
        }

        [ContextMenu("Clear story save")]
        private void ClearSave() => new StorySaveFile(_saveFileName).Delete();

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

            ChapterCampaignFlow.Restore(_zones, _progress);
            if (_arrival != null || _track.Current != null)
            {
                Arrive();
            }
        }

        private void PlacePlayer()
        {
            var point = RespawnPoint;
            _flow.Recentre(point);
            _player.Respawn(point);
            if (_track.Current == null && !string.IsNullOrEmpty(_chapterTitle))
            {
                _banner.Show(_chapterTitle);
            }

            Respawned?.Invoke();
        }

        private void Update()
        {
            var position = _player.transform.position;
            foreach (var zone in _zones)
            {
                zone.Tick(position, zone.CanEnter(_progress));
            }

            foreach (var checkpoint in _checkpoints)
            {
                checkpoint.Tick(position);
            }

            _environment.Tick(position, Time.deltaTime);
            _encounters.Tick(Time.deltaTime);
        }

        private void OnCheckpointReached(Checkpoint checkpoint)
        {
            if (!_track.TryReach(checkpoint.CheckpointId))
            {
                return;
            }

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

            _campaign.Enter(zone, _progress, _file);
            _encounters.Begin(zone);
        }
    }
}
