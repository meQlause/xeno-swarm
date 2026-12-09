using System.Collections.Generic;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Feedback
{
    public class DeathVariantPool : MonoBehaviour
    {
        private const int PoolCapacity = 32;
        private const int ShardCount = 6;
        private const float FullAngle = 360f;

        private readonly List<DeathSlot> _active = new List<DeathSlot>(PoolCapacity);

        [SerializeField]
        private GameObject _ashHuskPrefab;

        [SerializeField]
        private GameObject _iceShardsPrefab;

        [SerializeField]
        private GameObject _acidPuddlePrefab;

        private ObjectPool<DeathSlot> _huskPool;
        private ObjectPool<DeathSlot> _shardsPool;
        private ObjectPool<DeathSlot> _puddlePool;
        private Material _fallbackMaterial;

        public void Bind(FeedbackData data)
        {
            if (data == null)
            {
                return;
            }

            _ashHuskPrefab = data.AshHuskPrefab;
            _iceShardsPrefab = data.IceShardsPrefab;
            _acidPuddlePrefab = data.AcidPuddlePrefab;
        }

        public void Play(Vector3 position, DamageKind kind, bool isHeavyBlast)
        {
            if (kind == DamageKind.Plasma && !isHeavyBlast)
            {
                return;
            }

            EnsurePools();
            var pool = PoolFor(kind);
            var slot = pool.Get();
            slot.Pool = pool;
            slot.Root.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, Random.Range(0f, FullAngle), 0f));
            slot.Kind = kind;
            slot.Duration = ExplosionRules.DeathDuration(kind);
            slot.Color = ExplosionRules.ColorFor(kind);
            slot.Age = 0f;
            DeathVariantAnimator.Configure(slot);
            _active.Add(slot);
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                var slot = _active[index];
                slot.Age += deltaTime;
                if (slot.Age >= slot.Duration)
                {
                    _active.RemoveAt(index);
                    slot.Pool.Release(slot);
                    continue;
                }

                DeathVariantAnimator.Animate(slot);
            }
        }

        private void OnDestroy()
        {
            VfxPrimitives.SafeDestroy(_fallbackMaterial);
        }

        private void EnsurePools()
        {
            if (_huskPool != null)
            {
                return;
            }

            _huskPool = CreatePool(_ashHuskPrefab);
            _shardsPool = CreatePool(_iceShardsPrefab);
            _puddlePool = CreatePool(_acidPuddlePrefab);
        }

        private ObjectPool<DeathSlot> CreatePool(GameObject prefab)
        {
            return new ObjectPool<DeathSlot>(
                () => BuildSlot(prefab),
                slot => slot.Root.SetActive(true),
                slot => slot.Root.SetActive(false),
                slot => Destroy(slot.Root),
                false,
                PoolCapacity,
                PoolCapacity
            );
        }

        private ObjectPool<DeathSlot> PoolFor(DamageKind kind)
        {
            if (kind == DamageKind.Cryo)
            {
                return _shardsPool;
            }

            return kind == DamageKind.Acid ? _puddlePool : _huskPool;
        }

        private DeathSlot BuildSlot(GameObject prefab)
        {
            var root = new GameObject("DeathVariant");
            root.transform.SetParent(transform, false);
            if (prefab != null)
            {
                var instance = Instantiate(prefab, root.transform, false);
                var children = new Transform[instance.transform.childCount];
                for (var index = 0; index < children.Length; index++)
                {
                    children[index] = instance.transform.GetChild(index);
                }

                return new DeathSlot(root, instance.transform, children, false);
            }

            if (_fallbackMaterial == null)
            {
                _fallbackMaterial = VfxPrimitives.CreateUnlitMaterial();
            }

            var body = VfxPrimitives.CreatePart(root.transform, PrimitiveType.Capsule, _fallbackMaterial);
            var shards = new Transform[ShardCount];
            for (var index = 0; index < ShardCount; index++)
            {
                shards[index] = VfxPrimitives
                    .CreatePart(root.transform, PrimitiveType.Cube, _fallbackMaterial)
                    .transform;
            }

            return new DeathSlot(root, body.transform, shards, true);
        }
    }
}
