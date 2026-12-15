using ALS.Core;

namespace ALS.Weapons
{
    public class HeavyFireSet
    {
        private readonly EffectPool _hitEffects;
        private readonly EffectPool _blastEffects;
        private readonly HeavyArsenal _arsenal;

        public HeavyFireSet(WeaponCatalog catalog, HeavyKit kit, WeaponServices services, ISpawner spawner)
        {
            _hitEffects = new EffectPool(kit.HitEffect, kit.PoolSize, spawner);
            _blastEffects = new EffectPool(kit.BlastEffect, kit.PoolSize, spawner);
            var context = new FireContext(services, spawner, _hitEffects, _blastEffects);
            _arsenal = new HeavyArsenal(catalog, context, kit.Prefabs);
        }

        public IHeavyFire For(string weaponId) => _arsenal.For(weaponId);

        public void Tick(float deltaTime)
        {
            _hitEffects.Recycle();
            _blastEffects.Recycle();
            _arsenal.Tick(deltaTime);
        }
    }
}
