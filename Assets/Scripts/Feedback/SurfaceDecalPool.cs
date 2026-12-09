using System.Collections.Generic;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Feedback
{
    public class SurfaceDecalPool : MonoBehaviour
    {
        private const int MaxActive = 24;
        private const float FadeSeconds = 6f;
        private const float FadeStartRatio = 0.5f;
        private const float GroundOffset = 0.03f;
        private const float InitialAlpha = 0.85f;
        private const float FullAngle = 360f;
        private const float FlatRotation = 90f;
        private const float MinScale = 0.5f;
        private const float MaxScale = 3.2f;
        private const float RadiusToScale = 1.2f;

        private readonly List<DecalSlot> _active = new List<DecalSlot>(MaxActive);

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

        public void Bind(FeedbackData data)
        {
            if (data == null)
            {
                return;
            }

            _scorchPrefab = data.ScorchDecalPrefab;
            _frostPrefab = data.FrostDecalPrefab;
            _acidPrefab = data.AcidPuddlePrefab;
        }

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
            slot.Pool = pool;
            slot.Age = 0f;
            ConfigureSlot(slot, kind, position, radius);
            _active.Add(slot);
        }

        private static void ConfigureSlot(DecalSlot slot, DamageKind kind, Vector3 position, float radius)
        {
            var scale = Mathf.Clamp(radius * RadiusToScale, MinScale, MaxScale);
            slot.BaseScale = new Vector3(scale, 1f, scale);
            slot.Root.transform.SetPositionAndRotation(
                new Vector3(position.x, position.y + GroundOffset, position.z),
                Quaternion.Euler(0f, Random.Range(0f, FullAngle), 0f)
            );
            slot.Root.transform.localScale = slot.BaseScale;
            var color = ExplosionRules.ColorFor(kind);
            color.a = InitialAlpha;
            slot.BaseColor = color;
            if (slot.IsFallback)
            {
                VfxPrimitives.SetColor(slot.FallbackRenderer, slot.Block, color);
            }
        }

        private static void FadeSlot(DecalSlot slot)
        {
            var progress = slot.Age / FadeSeconds;
            if (slot.IsFallback)
            {
                var color = slot.BaseColor;
                color.a = InitialAlpha * (1f - progress);
                VfxPrimitives.SetColor(slot.FallbackRenderer, slot.Block, color);
                return;
            }

            if (progress > FadeStartRatio)
            {
                var factor = 1f - ((progress - FadeStartRatio) / (1f - FadeStartRatio));
                slot.Root.transform.localScale = slot.BaseScale * factor;
            }
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                var slot = _active[index];
                slot.Age += deltaTime;
                if (slot.Age >= FadeSeconds)
                {
                    ReleaseAt(index);
                    continue;
                }

                FadeSlot(slot);
            }
        }

        private void OnDestroy()
        {
            VfxPrimitives.SafeDestroy(_fallbackMaterial);
        }

        private void EnsurePools()
        {
            if (_scorchPool != null)
            {
                return;
            }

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
            var root = new GameObject("SurfaceDecal");
            root.transform.SetParent(transform, false);
            if (prefab != null)
            {
                Instantiate(prefab, root.transform, false);
                return new DecalSlot(root, null);
            }

            if (_fallbackMaterial == null)
            {
                _fallbackMaterial = VfxPrimitives.CreateUnlitMaterial();
            }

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
            var slot = _active[index];
            _active.RemoveAt(index);
            slot.Pool.Release(slot);
        }
    }
}
