using ALS.Core;
using ALS.Weapons;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public class HeavyPickups
    {
        private const string KeyPrefix = "pickup:";
        private readonly WeaponCatalog _catalog;
        private readonly WeaponLoadout _loadout;
        private readonly ObjectPool<HeavyPickup> _drops;
        private StoryProgress _progress;
        private Transform _player;

        public HeavyPickups(WeaponCatalog catalog, WeaponLoadout loadout, HeavyPickup dropPrefab, ISpawner spawner)
        {
            _catalog = catalog;
            _loadout = loadout;
            _drops = new ObjectPool<HeavyPickup>(
                () => CreateDrop(dropPrefab, spawner),
                pickup => pickup.gameObject.SetActive(true),
                pickup => pickup.gameObject.SetActive(false),
                PooledObjects.Destroy
            );
            loadout.Displaced += Drop;
        }

        public void Bind(StoryProgress progress, Transform player)
        {
            _progress = progress;
            _player = player;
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

        private void BindScene(Scene scene, LoadSceneMode mode)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                BindPlaced(root.GetComponentsInChildren<HeavyPickup>(true));
            }
        }

        private void BindPlaced(HeavyPickup[] placed)
        {
            foreach (var pickup in placed)
            {
                if (_progress.IsCompleted(KeyPrefix + pickup.PickupId))
                {
                    pickup.gameObject.SetActive(false);
                    continue;
                }

                pickup.Bind(_player);
                pickup.Touched += Collect;
            }
        }

        private HeavyPickup CreateDrop(HeavyPickup prefab, ISpawner spawner)
        {
            var pickup = spawner.Spawn(prefab);
            pickup.Touched += Collect;
            return pickup;
        }

        private void Drop(HeavyStack stack)
        {
            var pickup = _drops.Get();
            pickup.Bind(_player);
            pickup.Place(stack, _player.position);
        }

        private void Collect(HeavyPickup pickup)
        {
            var data = _catalog.Find(pickup.WeaponId);
            var isFull = data != null && data.WeaponId == _loadout.HeavyId && _loadout.Reserve >= _loadout.MaxReserve;
            if (data == null || isFull)
            {
                return;
            }

            var stack = pickup.HasStack
                ? pickup.Stack
                : new HeavyStack(data.WeaponId, data.MagazineSize, data.PickupReserve);
            if (pickup.PickupId.Length > 0)
            {
                _progress.Complete(KeyPrefix + pickup.PickupId);
                pickup.gameObject.SetActive(false);
            }
            else
            {
                _drops.Release(pickup);
            }

            _loadout.Equip(stack);
        }
    }
}
