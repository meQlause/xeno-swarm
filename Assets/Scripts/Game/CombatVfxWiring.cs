using ALS.Core;
using ALS.Enemies;
using ALS.Feedback;
using ALS.Map;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class CombatVfxWiring
    {
        private const float BarrelBlastRadius = 4f;
        private const float BossBlastRadius = 4.5f;

        private readonly ElementalExplosionPool _explosions;
        private readonly DeathVariantPool _deaths;

        public CombatVfxWiring(CameraShaker shaker, FeedbackData data)
        {
            var host = new GameObject("CombatVfx");
            var decals = host.AddComponent<SurfaceDecalPool>();
            decals.Bind(data);
            _explosions = host.AddComponent<ElementalExplosionPool>();
            _deaths = host.AddComponent<DeathVariantPool>();
            _deaths.Bind(data);
            _explosions.Bind(decals, shaker, data.ExplosionImpulse);
        }

        public void BindWorld(WeaponMount weapon, PropField props, BossSpawner bosses)
        {
            weapon.Blasted += PlayExplosion;
            props.BarrelExploded += position => _explosions.Play(DamageKind.Fire, position, BarrelBlastRadius);
            bosses.Died += (position, _) => _explosions.Play(DamageKind.Acid, position, BossBlastRadius);
        }

        public void BindUnits(BurrowSpawner burrows, HeavyMount heavy)
        {
            burrows.CrawlerDiedWithKind += _deaths.Play;
            if (heavy != null)
            {
                heavy.Blasted += PlayExplosion;
            }
        }

        private void PlayExplosion(Vector3 position, float radius, DamageKind kind)
        {
            _explosions.Play(kind, position, radius);
        }
    }
}
