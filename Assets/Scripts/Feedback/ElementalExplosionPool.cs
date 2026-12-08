using System.Collections.Generic;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Feedback
{
    public class ElementalExplosionPool : MonoBehaviour
    {
        private const int PoolCapacity = 16;
        private const int ChunkCount = 6;
        private const float TotalDuration = 0.45f;
        private const float FlashDuration = 0.18f;
        private const float RingDuration = 0.35f;
        private const float RingHeight = 0.04f;
        private const float ChunkSize = 0.18f;
        private const float ChunkSpeed = 5.5f;
        private const float ChunkLift = 4f;
        private const float ChunkGravity = 14f;

        private readonly List<ExplosionSlot> _active = new List<ExplosionSlot>(PoolCapacity);

        private ObjectPool<ExplosionSlot> _pool;
        private SurfaceDecalPool _decals;
        private CameraShaker _shaker;
        private Material _material;
        private float _baseShake;

        public void Bind(SurfaceDecalPool decals, CameraShaker shaker, float baseShake)
        {
            _decals = decals;
            _shaker = shaker;
            _baseShake = baseShake;
            EnsurePool();
        }

        public void Play(DamageKind kind, Vector3 position, float radius)
        {
            EnsurePool();
            var slot = _pool.Get();
            slot.Root.transform.position = position;
            slot.Color = ExplosionRules.ColorFor(kind);
            slot.Radius = Mathf.Max(0.5f, radius);
            slot.Age = 0f;
            ResetChunks(slot);
            _active.Add(slot);
            _decals?.Spawn(kind, position, slot.Radius);
            _shaker?.Shake(ExplosionRules.ShakeForRadius(slot.Radius, _baseShake));
        }

        private static void ResetChunks(ExplosionSlot slot)
        {
            for (var index = 0; index < ChunkCount; index++)
            {
                slot.Chunks[index].localPosition = Vector3.zero;
                slot.Chunks[index].localScale = Vector3.one * ChunkSize;
            }
        }

        private static void AnimateSlot(ExplosionSlot slot)
        {
            var ringProgress = Mathf.Clamp01(slot.Age / RingDuration);
            var ringDiameter = Mathf.Lerp(0.3f, slot.Radius * 2f, ringProgress);
            slot.Ring.transform.localScale = new Vector3(ringDiameter, RingHeight, ringDiameter);
            var ringColor = slot.Color;
            ringColor.a = 1f - ringProgress;
            VfxPrimitives.SetColor(slot.RingRenderer, slot.Block, ringColor);
            var flashProgress = Mathf.Clamp01(slot.Age / FlashDuration);
            slot.Flash.transform.localScale = Vector3.one * Mathf.Lerp(slot.Radius * 0.9f, 0f, flashProgress);
            VfxPrimitives.SetColor(slot.FlashRenderer, slot.Block, Color.Lerp(Color.white, slot.Color, flashProgress));
            AnimateChunks(slot);
        }

        private static void AnimateChunks(ExplosionSlot slot)
        {
            var chunkColor = slot.Color;
            chunkColor.a = 1f - Mathf.Clamp01(slot.Age / TotalDuration);
            for (var index = 0; index < ChunkCount; index++)
            {
                var angle = (index / (float)ChunkCount) * Mathf.PI * 2f;
                var horizontal = ChunkSpeed * slot.Age;
                var vertical = (ChunkLift * slot.Age) - (0.5f * ChunkGravity * slot.Age * slot.Age);
                var pos = new Vector3(
                    Mathf.Cos(angle) * horizontal,
                    Mathf.Max(0f, vertical),
                    Mathf.Sin(angle) * horizontal
                );
                slot.Chunks[index].localPosition = pos;
                VfxPrimitives.SetColor(slot.ChunkRenderers[index], slot.Block, chunkColor);
            }
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                var slot = _active[index];
                slot.Age += deltaTime;
                if (slot.Age >= TotalDuration)
                {
                    _active.RemoveAt(index);
                    _pool.Release(slot);
                    continue;
                }

                AnimateSlot(slot);
            }
        }

        private void OnDestroy()
        {
            if (_material != null)
            {
                Destroy(_material);
            }
        }

        private void EnsurePool()
        {
            if (_pool != null)
            {
                return;
            }

            _material = VfxPrimitives.CreateUnlitMaterial();
            _pool = new ObjectPool<ExplosionSlot>(
                BuildSlot,
                slot => slot.Root.SetActive(true),
                slot => slot.Root.SetActive(false),
                slot => Destroy(slot.Root),
                false,
                PoolCapacity,
                PoolCapacity
            );
        }

        private ExplosionSlot BuildSlot()
        {
            var root = new GameObject("ElementalExplosion");
            root.transform.SetParent(transform, false);
            var ring = VfxPrimitives.CreatePart(root.transform, PrimitiveType.Cylinder, _material);
            var flash = VfxPrimitives.CreatePart(root.transform, PrimitiveType.Sphere, _material);
            var chunks = new Transform[ChunkCount];
            for (var index = 0; index < ChunkCount; index++)
            {
                var chunk = VfxPrimitives.CreatePart(root.transform, PrimitiveType.Cube, _material);
                chunk.transform.localScale = Vector3.one * ChunkSize;
                chunks[index] = chunk.transform;
            }

            return new ExplosionSlot(root, ring, flash, chunks);
        }

        private sealed class ExplosionSlot
        {
            public ExplosionSlot(GameObject root, GameObject ring, GameObject flash, Transform[] chunks)
            {
                Root = root;
                Ring = ring;
                Flash = flash;
                RingRenderer = ring.GetComponent<Renderer>();
                FlashRenderer = flash.GetComponent<Renderer>();
                Chunks = chunks;
                ChunkRenderers = new Renderer[chunks.Length];
                for (var index = 0; index < chunks.Length; index++)
                {
                    ChunkRenderers[index] = chunks[index].GetComponent<Renderer>();
                }

                Block = new MaterialPropertyBlock();
            }

            public GameObject Root { get; }
            public GameObject Ring { get; }
            public GameObject Flash { get; }
            public Renderer RingRenderer { get; }
            public Renderer FlashRenderer { get; }
            public Transform[] Chunks { get; }
            public Renderer[] ChunkRenderers { get; }
            public MaterialPropertyBlock Block { get; }
            public Color Color { get; set; }
            public float Radius { get; set; }
            public float Age { get; set; }
        }
    }
}
