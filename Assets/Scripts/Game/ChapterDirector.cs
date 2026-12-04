using System.Collections.Generic;
using ALS.Enemies;
using ALS.Navigation;
using UnityEngine;

namespace ALS.Game
{
    public class ChapterDirector : MonoBehaviour
    {
        private readonly List<ActiveEncounter> _active = new List<ActiveEncounter>();

        [SerializeField]
        private ChapterZone[] _zones;

        [SerializeField]
        private string _completeMessage = "Ch1 complete";

        private FlowFieldService _flow;
        private BurrowSpawner _spawner;
        private Transform _player;

        public void Bind(FlowFieldService flow, BurrowSpawner spawner, Transform player)
        {
            _player = player;
            _flow = flow;
            _spawner = spawner;
            foreach (var zone in _zones)
            {
                zone.Entered += OnZoneEntered;
            }
        }

        private void Update()
        {
            foreach (var zone in _zones)
            {
                zone.Tick(_player.position);
            }

            for (var index = _active.Count - 1; index >= 0; index--)
            {
                var encounter = _active[index];
                SpawnDue(encounter, encounter.Run.Advance(Time.deltaTime));
                if (encounter.Run.IsDone)
                {
                    _active.RemoveAt(index);
                }
            }
        }

        private void OnZoneEntered(ChapterZone zone)
        {
            _flow.Recentre(zone.transform.position);
            if (zone.IsExit)
            {
                Debug.Log(_completeMessage);
            }

            var data = zone.TakeEncounter();
            if (data != null)
            {
                _active.Add(new ActiveEncounter(zone, data.CreateRun()));
            }
        }

        private void SpawnDue(ActiveEncounter encounter, int due)
        {
            var first = encounter.Run.Spawned - due;
            for (var offset = 0; offset < due; offset++)
            {
                _spawner.SpawnAt(encounter.Zone.SpawnPointAt(first + offset));
            }
        }

        private sealed class ActiveEncounter
        {
            public ActiveEncounter(ChapterZone zone, EncounterRun run)
            {
                Zone = zone;
                Run = run;
            }

            public ChapterZone Zone { get; }

            public EncounterRun Run { get; }
        }
    }
}
