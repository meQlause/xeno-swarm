using System.Collections.Generic;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Feedback
{
    public class SurfaceDecalPool : MonoBehaviour
    {
        private const int MaxActive = 24;
        private const float FadeSeconds = 20f;
        private const float GroundOffset = 0.03f;
        private const float InitialAlpha = 0.85f;
        private const float FullAngle = 360f;
        private const float FlatRotation = 90f;

        private readonly List<ActiveDecal> _active = new List<ActiveDecal>(MaxActive);

        [SerializeField]
        private GameObject _scorchPrefab;

        [SerializeField]
        private GameObject _frostPrefab;

        [SerializeField]
        private GameObject _acidPrefab;

        private ObjectPool<DecalSlot> _scorchPool;
        private ObjectPool<DecalSlot> _frostPool;
        private ObjectPool<DecalSlot> _acidPool;
        private Material _fallbackMaterial;

        public void Spawn(DamageKind kind, Vector3 position, float radius)
        {
            EnsurePools();
            var pool = PoolFor(kind);
            if (pool == null)
            {
                return;
            }

            if (_active.Count >= MaxActive)
            {
                ReleaseAt(0);
            }

            var slot = pool.Get();
            var scale = Mathf.Max(0.5f, radius * 2f);
            slot.Root.transform.SetPositionAndRotation(
                new Vector3(position.x, position.y + GroundOffset, position.z),
                Quaternion.Euler(0f, Random.Range(0f, FullAngle), 0f)
            );
            slot.Root.transform.localScale = new Vector3(scale, 1f, scale);
            var color = ExplosionRules.ColorFor(kind);
            color.a = InitialAlpha;
            VfxPrimitives.SetColor(slot.Renderer, slot.Block, color);
            _active.Add(new ActiveDecal(slot, pool, color));
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                var entry = _active[index];
                entry.Age += deltaTime;
                if (entry.Age >= FadeSeconds)
                {
                    ReleaseAt(index);
                    continue;
                }

                var color = entry.BaseColor;
                color.a = InitialAlpha * (1f - (entry.Age / FadeSeconds));
                VfxPrimitives.SetColor(entry.Slot.Renderer, entry.Slot.Block, color);
            }
        }

        private void OnDestroy()
        {
            if (_fallbackMaterial != null)
            {
                Destroy(_fallbackMaterial);
            }
        }

        private void EnsurePools()
        {
            if (_scorchPool != null)
            {
                return;
            }

            _fallbackMaterial = VfxPrimitives.CreateUnlitMaterial();
            _scorchPool = CreatePool(_scorchPrefab);
            _frostPool = CreatePool(_frostPrefab);
            _acidPool = CreatePool(_acidPrefab);
        }

        private ObjectPool<DecalSlot> CreatePool(GameObject prefab)
        {
            return new ObjectPool<DecalSlot>(
                () => BuildSlot(prefab),
                slot => slot.Root.SetActive(true),
                slot => slot.Root.SetActive(false),
                slot => Destroy(slot.Root),
                false,
                MaxActive,
                MaxActive
            );
        }

        private DecalSlot BuildSlot(GameObject prefab)
        {
            if (prefab != null)
            {
                var instance = Instantiate(prefab, transform);
                return new DecalSlot(instance, instance.GetComponentInChildren<Renderer>());
            }

            var root = new GameObject("SurfaceDecal");
            root.transform.SetParent(transform, false);
            var quad = VfxPrimitives.CreatePart(root.transform, PrimitiveType.Quad, _fallbackMaterial);
            quad.transform.localRotation = Quaternion.Euler(FlatRotation, 0f, 0f);
            return new DecalSlot(root, quad.GetComponent<Renderer>());
        }

        private ObjectPool<DecalSlot> PoolFor(DamageKind kind)
        {
            if (ExplosionRules.HasFrostDecal(kind))
            {
                return _frostPool;
            }

            if (ExplosionRules.HasAcidPuddle(kind))
            {
                return _acidPool;
            }

            return ExplosionRules.HasScorchDecal(kind) ? _scorchPool : null;
        }

        private void ReleaseAt(int index)
        {
            var entry = _active[index];
            _active.RemoveAt(index);
            entry.Pool.Release(entry.Slot);
        }

        private sealed class DecalSlot
        {
            public DecalSlot(GameObject root, Renderer renderer)
            {
                Root = root;
                Renderer = renderer;
                Block = new MaterialPropertyBlock();
            }

            public GameObject Root { get; }

            public Renderer Renderer { get; }

            public MaterialPropertyBlock Block { get; }
        }

        private sealed class ActiveDecal
        {
            public ActiveDecal(DecalSlot slot, ObjectPool<DecalSlot> pool, Color baseColor)
            {
                Slot = slot;
                Pool = pool;
                BaseColor = baseColor;
            }

            public DecalSlot Slot { get; }

            public ObjectPool<DecalSlot> Pool { get; }

            public Color BaseColor { get; }

            public float Age { get; set; }
        }
    }
}
