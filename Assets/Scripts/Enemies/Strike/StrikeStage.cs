using System;
using System.Collections.Generic;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public sealed class StrikeStage
    {
        private readonly Dictionary<StampEffect, StampEffect> _effects = new Dictionary<StampEffect, StampEffect>();
        private readonly ISpawner _spawner;

        public StrikeStage(ISpawner spawner)
        {
            _spawner = spawner;
        }

        public event Action<StrikeSound, Vector3> Sounded;

        internal void Burst(StampEffect prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab != null)
            {
                Find(prefab).Burst(position, rotation);
            }
        }

        internal void Flow(StampEffect prefab, Pose pose, float deltaTime)
        {
            if (prefab != null)
            {
                Find(prefab).Flow(pose.position, pose.rotation, deltaTime);
            }
        }

        internal void Sound(StrikeSound sound, Vector3 position)
        {
            if (sound != StrikeSound.None)
            {
                Sounded?.Invoke(sound, position);
            }
        }

        private StampEffect Find(StampEffect prefab)
        {
            if (!_effects.TryGetValue(prefab, out var effect))
            {
                effect = _spawner.Spawn(prefab);
                _effects.Add(prefab, effect);
            }

            return effect;
        }
    }
}
