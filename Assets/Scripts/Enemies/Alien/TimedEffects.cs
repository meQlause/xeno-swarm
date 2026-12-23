using System.Collections.Generic;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Enemies
{
    internal sealed class TimedEffects
    {
        private readonly ObjectPool<GameObject> _pool;
        private readonly List<(GameObject Effect, float Remaining)> _live = new List<(GameObject, float)>();

        internal TimedEffects(GameObject prefab, ISpawner spawner, int capacity)
        {
            _pool = new ObjectPool<GameObject>(
                () => spawner.Spawn(prefab),
                effect => effect.SetActive(true),
                effect => effect.SetActive(false),
                Object.Destroy,
                false,
                capacity,
                capacity
            );
        }

        internal void Show(Vector3 position, float scale, float seconds)
        {
            var effect = _pool.Get();
            effect.transform.position = position;
            effect.transform.localScale = Vector3.one * scale;
            _live.Add((effect, seconds));
        }

        internal void Tick(float deltaTime)
        {
            for (var index = _live.Count - 1; index >= 0; index--)
            {
                var entry = _live[index];
                entry.Remaining -= deltaTime;
                _live[index] = entry;
                if (entry.Remaining <= 0f)
                {
                    _live.RemoveAt(index);
                    _pool.Release(entry.Effect);
                }
            }
        }

        internal void Clear()
        {
            for (var index = _live.Count - 1; index >= 0; index--)
            {
                _pool.Release(_live[index].Effect);
            }

            _live.Clear();
        }
    }
}
