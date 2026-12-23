using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class HeavyFireSet
    {
        private readonly HeavyKit _kit;
        private readonly WeaponServices _services;
        private readonly ISpawner _spawner;
        private readonly EffectLibrary _library;
        private readonly HeavyArsenal _arsenal;

        public HeavyFireSet(WeaponCatalog catalog, HeavyKit kit, WeaponServices services, ISpawner spawner)
        {
            _kit = kit;
            _services = services;
            _spawner = spawner;
            _library = new EffectLibrary(kit.PoolSize, spawner);
            _arsenal = new HeavyArsenal(catalog, CreateContext, kit.Prefabs);
        }

        public IHeavyFire For(string weaponId) => _arsenal.For(weaponId);

        public void PlayMuzzle(ShotLook look, Vector3 origin, Vector3 aim)
        {
            _library.For(_kit.Effects.MuzzleFor(look)).Play(origin, Quaternion.LookRotation(aim));
        }

        public void Tick(float deltaTime)
        {
            _library.Recycle();
            _arsenal.Tick(deltaTime);
        }

        private FireContext CreateContext(HeavyWeaponData data)
        {
            var look = data.Look;
            var prefabs = _kit.Effects;
            var hasArc = look != null && look.Arc != null;
            var effects = new ShotEffects(
                _library.For(prefabs.ImpactFor(look)),
                _library.For(prefabs.IgnitedFor(look)),
                _library.For(prefabs.BlastFor(look)),
                hasArc ? new LightningPool(look.Arc, _kit.PoolSize, _spawner) : null
            );
            return new FireContext(_services, _spawner, effects);
        }
    }
}
