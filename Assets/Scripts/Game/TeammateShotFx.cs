using ALS.Audio;
using ALS.Core;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class TeammateShotFx : MonoBehaviour
    {
        [SerializeField]
        private ParticleSystem _muzzlePrefab;

        [SerializeField]
        private ShotLimits _limits;

        [SerializeField]
        private SfxPlayer _sfx;

        private WaveArsenal _arsenal;
        private EffectLibrary _library;
        private BoltPool _bolts;
        private HeavyFireSet _heavies;

        public void Bind(WaveArsenal arsenal, WeaponData pistol, WeaponServices services, ISpawner spawner)
        {
            _arsenal = arsenal;
            _library = new EffectLibrary(_limits.TeammateEffectPoolSize, spawner);
            var kit = arsenal.HeavyMount.Kit;
            var impacts = _library.For(kit.Effects.ImpactFor(null));
            var context = new FireContext(services, spawner, new ShotEffects(impacts, impacts, null, null));
            _bolts = new BoltPool(kit.Prefabs.Bolt, pistol, context, new BoltSkin(WeaponIds.Pistol, null));
            _heavies = new HeavyFireSet(arsenal.Catalog, kit, services, spawner);
        }

        public void Play(ShotNotice notice, Transform shooter)
        {
            var origin = notice.Request.Origin;
            var heading = ShotRules.DirectionFromYaw(notice.Request.YawDegrees);
            if (notice.WeaponIndex < _arsenal.Catalog.Heavies.Length)
            {
                var weapon = _arsenal.Catalog.Heavies[notice.WeaponIndex];
                _heavies.PlayMuzzle(weapon.Look, origin, heading);
                _heavies.For(weapon.WeaponId).Fire(origin, heading, shooter);
                PlaySound(weapon.WeaponId, origin);
                return;
            }

            _library.For(_muzzlePrefab).Play(origin, Quaternion.LookRotation(heading));
            _bolts.Launch(origin, heading, shooter);
            PlaySound(WeaponIds.Pistol, origin);
        }

        private void PlaySound(string weaponId, Vector3 origin)
        {
            var entry = _arsenal.HeavyFeel.Find(weaponId);
            if (entry != null)
            {
                _sfx.Play(entry.Sound, origin);
            }
        }

        private void Update()
        {
            _library?.Recycle();
            _heavies?.Tick(Time.deltaTime);
        }
    }
}
