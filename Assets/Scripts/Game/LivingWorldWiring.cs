using System.Collections.Generic;
using ALS.Critters;
using ALS.Feedback;
using ALS.Progression;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public class LivingWorldWiring
    {
        private const int StoryAmbientSeed = 401;
        private const int WaveAmbientSeed = 207;
        private const float WaveAreaSize = 34f;
        private const float StoryCenterX = 25f;
        private const float StoryCenterZ = -40f;
        private const float StoryAreaSize = 140f;

        private readonly Transform _player;
        private readonly PickupField _scrapField;
        private readonly List<ScavengerCritter> _scavengers = new List<ScavengerCritter>();

        private AmbientScatter _scatter;

        public LivingWorldWiring(Transform player, PickupField scrapField)
        {
            _player = player;
            _scrapField = scrapField;
        }

        public static LivingWorldWiring BindStory(Transform player, PickupField scrapField)
        {
            var wiring = new LivingWorldWiring(player, scrapField);
            var area = new Bounds(
                new Vector3(StoryCenterX, 0f, StoryCenterZ),
                new Vector3(StoryAreaSize, 0f, StoryAreaSize)
            );
            wiring.Bind(area, StoryAmbientSeed, AmbientKind.DriftingSpores);
            return wiring;
        }

        public static LivingWorldWiring BindWave(Transform player)
        {
            var wiring = new LivingWorldWiring(player, null);
            var area = new Bounds(Vector3.zero, new Vector3(WaveAreaSize, 0f, WaveAreaSize));
            wiring.Bind(area, WaveAmbientSeed, AmbientKind.SmokeColumn);
            return wiring;
        }

        public void Bind(Bounds ambientArea, int seed, AmbientKind biomeDrift)
        {
            for (var index = 0; index < SceneManager.sceneCount; index++)
            {
                BindScene(SceneManager.GetSceneAt(index), LoadSceneMode.Additive);
            }

            SceneManager.sceneLoaded += BindScene;
            var host = new GameObject("AmbientScatter");
            _scatter = host.AddComponent<AmbientScatter>();
            _scatter.Bind(ambientArea, seed, biomeDrift);
        }

        public void Release()
        {
            SceneManager.sceneLoaded -= BindScene;
            for (var index = 0; index < _scavengers.Count; index++)
            {
                if (_scavengers[index] != null)
                {
                    _scavengers[index].ScrapDropped -= OnScrapDropped;
                }
            }

            _scavengers.Clear();
            if (_scatter != null)
            {
                Object.Destroy(_scatter.gameObject);
                _scatter = null;
            }
        }

        private void BindScene(Scene scene, LoadSceneMode mode)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                BindCritters(root.GetComponentsInChildren<CritterBase>(true));
            }
        }

        private void BindCritters(CritterBase[] critters)
        {
            for (var index = 0; index < critters.Length; index++)
            {
                var critter = critters[index];
                critter.BindPlayer(_player);
                if (critter is FlockCritterGroup flock)
                {
                    flock.BindSpawner(new PrefabSpawner());
                }

                if (critter is ScavengerCritter scavenger && _scrapField != null && !_scavengers.Contains(scavenger))
                {
                    _scavengers.Add(scavenger);
                    scavenger.ScrapDropped += OnScrapDropped;
                }
            }
        }

        private void OnScrapDropped(Vector3 position, int amount)
        {
            _scrapField.Drop(position, amount);
        }
    }
}
