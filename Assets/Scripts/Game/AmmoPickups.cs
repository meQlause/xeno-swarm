using ALS.Core;
using ALS.Progression;
using ALS.Weapons;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public class AmmoPickups
    {
        private readonly WeaponLoadout _loadout;
        private readonly Transform _player;
        private readonly ObjectPool<AmmoPickup> _drops;
        private StoryProgress _progress;

        public AmmoPickups(WeaponLoadout loadout, Transform player, AmmoPickup prefab, ISpawner spawner)
        {
            _loadout = loadout;
            _player = player;
            _drops = new ObjectPool<AmmoPickup>(
                () => Create(prefab, spawner),
                pickup => pickup.gameObject.SetActive(true),
                pickup => pickup.gameObject.SetActive(false),
                PooledObjects.Destroy
            );
        }

        public void Bind(StoryProgress progress)
        {
            _progress = progress;
            for (var index = 0; index < SceneManager.sceneCount; index++)
            {
                BindScene(SceneManager.GetSceneAt(index), LoadSceneMode.Additive);
            }

            SceneManager.sceneLoaded += BindScene;
        }

        public void Release()
        {
            SceneManager.sceneLoaded -= BindScene;
        }

        public void Drop(Vector3 position)
        {
            if (_loadout.HasHeavy || _loadout.Pistol.IsConfigured)
            {
                var pickup = _drops.Get();
                pickup.transform.position = position;
            }
        }

        private AmmoPickup Create(AmmoPickup prefab, ISpawner spawner)
        {
            var pickup = spawner.Spawn(prefab);
            pickup.Bind(_loadout, _player);
            pickup.Collected += _drops.Release;
            return pickup;
        }

        private void BindScene(Scene scene, LoadSceneMode mode)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                BindPlaced(root.GetComponentsInChildren<AmmoPickup>(true));
            }
        }

        private void BindPlaced(AmmoPickup[] placed)
        {
            foreach (var pickup in placed)
            {
                var key = WorldKeys.KeyFor(WorldKeys.Ammo, pickup.PickupId);
                if (key.Length > 0 && _progress.IsCompleted(key))
                {
                    pickup.gameObject.SetActive(false);
                    continue;
                }

                pickup.Bind(_loadout, _player);
                if (key.Length > 0)
                {
                    pickup.Collected += _ => _progress.Complete(key);
                }
            }
        }
    }
}
