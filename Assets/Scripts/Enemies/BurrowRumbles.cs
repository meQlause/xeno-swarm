using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BurrowRumbles
    {
        private readonly ParticleSystem[] _effects;
        private readonly int[] _pending;

        internal BurrowRumbles(ISpawner spawner, ParticleSystem prefab, BurrowPoint[] burrows)
        {
            _effects = new ParticleSystem[burrows.Length];
            _pending = new int[burrows.Length];
            for (var index = 0; index < burrows.Length; index++)
            {
                var anchor = burrows[index].Rumble;
                var effect = spawner.Spawn(prefab);
                effect.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
                effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                _effects[index] = effect;
            }
        }

        internal void StopAll()
        {
            for (var index = 0; index < _effects.Length; index++)
            {
                _pending[index] = 0;
                _effects[index].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        internal void Start(int burrow)
        {
            _pending[burrow]++;
            _effects[burrow].Play(true);
        }

        internal void Stop(int burrow)
        {
            _pending[burrow]--;
            if (_pending[burrow] == 0)
            {
                _effects[burrow].Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}
