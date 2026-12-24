using System;
using System.Collections.Generic;
using ALS.Core;
using ALS.Enemies;
using UnityEngine;

namespace ALS.Game
{
    public sealed class EncounterTracker
    {
        private const string HalfSuffix = "-half";
        private readonly List<ActiveEncounter> _active = new List<ActiveEncounter>();
        private readonly Dictionary<CrawlerController, ActiveEncounter> _owners =
            new Dictionary<CrawlerController, ActiveEncounter>();
        private readonly BurrowSpawner _spawner;
        private readonly StoryProgress _progress;

        public EncounterTracker(BurrowSpawner spawner, StoryProgress progress)
        {
            _spawner = spawner;
            _progress = progress;
            _spawner.CrawlerDefeated += OnDefeated;
        }

        public event Action<StoryEnemyKind, Vector3> Spawned;
        public event Action HalfPassed;

        public void Begin(ChapterZone zone)
        {
            var data = zone.TakeEncounter();
            if (data != null)
            {
                _active.Add(new ActiveEncounter(zone, data, _progress.IsCompleted(zone.ZoneId + HalfSuffix)));
            }
        }

        public void Clear()
        {
            _active.Clear();
            _owners.Clear();
        }

        public void Tick(float deltaTime)
        {
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                var encounter = _active[index];
                SpawnDue(encounter, encounter.Run.Advance(deltaTime, _spawner.SpawnCapacity));
                if (encounter.TryPassHalf())
                {
                    _progress.Complete(encounter.Zone.ZoneId + HalfSuffix);
                    HalfPassed?.Invoke();
                }

                if (encounter.Run.IsCleared(encounter.Alive))
                {
                    _progress.Complete(encounter.Zone.ZoneId);
                    _active.RemoveAt(index);
                }
            }
        }

        private void SpawnDue(ActiveEncounter encounter, int due)
        {
            var first = encounter.Run.Spawned - due;
            for (var offset = 0; offset < due; offset++)
            {
                if (encounter.Zone.TrySpawnPoint(first + offset, out var point, out var kind))
                {
                    var crawler = _spawner.SpawnTrackedAt(point, kind);
                    _owners.Add(crawler, encounter);
                    encounter.Alive++;
                    Spawned?.Invoke(kind, point);
                }
            }
        }

        private void OnDefeated(CrawlerController crawler)
        {
            if (_owners.Remove(crawler, out var encounter))
            {
                encounter.Alive--;
            }
        }
    }
}
