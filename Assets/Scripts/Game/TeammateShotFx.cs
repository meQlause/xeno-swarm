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

        private EffectPool _muzzles;

        public void Bind(ISpawner spawner)
        {
            _muzzles = new EffectPool(_muzzlePrefab, _limits.TeammateEffectPoolSize, spawner);
        }

        public void Play(ShotRequest request)
        {
            var heading = ShotRules.DirectionFromYaw(request.YawDegrees);
            _muzzles.Play(request.Origin, Quaternion.LookRotation(heading));
        }

        private void Update() => _muzzles?.Recycle();
    }
}
