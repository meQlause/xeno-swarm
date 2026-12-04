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

        public void Bind()
        {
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
            if (_loadout.HasHeavy)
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
                foreach (var pickup in root.GetComponentsInChildren<AmmoPickup>(true))
                {
                    pickup.Bind(_loadout, _player);
                }
            }
        }
    }
}
