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
        private const float ShardSpeed = 3.2f;
        private const float ShardLift = 2.6f;
        private const float ShardGravity = 11f;
        private const float ShardScale = 0.22f;
        private const float PuddleRadius = 1.4f;
        private const float PuddleHeight = 0.04f;
        private const float TwitchHz = 45f;
        private const float TwitchOffset = 0.14f;

        private readonly List<DeathSlot> _active = new List<DeathSlot>(PoolCapacity);

        private ObjectPool<DeathSlot> _pool;
        private Material _material;

        public void Play(Vector3 position, DamageKind kind, bool isHeavyBlast)
        {
            if (kind == DamageKind.Plasma && !isHeavyBlast)
            {
                return;
            }

            EnsurePool();
            var slot = _pool.Get();
            slot.Root.transform.position = position;
            slot.Kind = kind;
            slot.Duration = ExplosionRules.DeathDuration(kind);
            slot.Color = ExplosionRules.ColorFor(kind);
            slot.Age = 0f;
            ConfigureVisual(slot);
            _active.Add(slot);
        }

        private static void ConfigureVisual(DeathSlot slot)
        {
            var useShards = slot.Kind == DamageKind.Cryo || slot.Kind == DamageKind.Plasma;
            slot.Body.SetActive(!useShards);
            for (var index = 0; index < ShardCount; index++)
            {
                slot.Shards[index].gameObject.SetActive(useShards);
                slot.Shards[index].localPosition = Vector3.zero;
                slot.Shards[index].localScale = Vector3.one * ShardScale;
            }

            slot.Body.transform.localPosition = Vector3.zero;
            slot.Body.transform.localScale = Vector3.one;
        }

        private static void AnimateSlot(DeathSlot slot)
        {
            var progress = Mathf.Clamp01(slot.Age / slot.Duration);
            if (slot.Kind == DamageKind.Cryo || slot.Kind == DamageKind.Plasma)
            {
                AnimateShards(slot, progress);
                return;
            }

            if (slot.Kind == DamageKind.Shock)
            {
                var jitter = Mathf.Sin(slot.Age * TwitchHz) * TwitchOffset;
                slot.Body.transform.localPosition = new Vector3(jitter, 0.35f, -jitter);
                slot.Body.transform.localScale = Vector3.one * (1f - (progress * 0.4f));
            }
            else if (slot.Kind == DamageKind.Acid)
            {
                var spread = Mathf.Lerp(0.4f, PuddleRadius, Mathf.Clamp01(progress * 3f));
                slot.Body.transform.localScale = new Vector3(spread, PuddleHeight, spread);
            }
            else
            {
                slot.Body.transform.localScale = Vector3.one * (1f - progress);
            }

            var color = slot.Color;
            color.a = 1f - progress;
            VfxPrimitives.SetColor(slot.BodyRenderer, slot.Block, color);
        }

        private static void AnimateShards(DeathSlot slot, float progress)
        {
            var color = slot.Color;
            color.a = 1f - progress;
            for (var index = 0; index < ShardCount; index++)
            {
                var angle = (index / (float)ShardCount) * Mathf.PI * 2f;
                var horizontal = ShardSpeed * slot.Age;
                var vertical = (ShardLift * slot.Age) - (0.5f * ShardGravity * slot.Age * slot.Age);
                var pos = new Vector3(
                    Mathf.Cos(angle) * horizontal,
                    Mathf.Max(0f, vertical),
                    Mathf.Sin(angle) * horizontal
                );
                slot.Shards[index].localPosition = pos;
                slot.Shards[index].localScale = Vector3.one * (ShardScale * (1f - progress));
                VfxPrimitives.SetColor(slot.ShardRenderers[index], slot.Block, color);
            }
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
            _pool = new ObjectPool<DeathSlot>(
                BuildSlot,
                slot => slot.Root.SetActive(true),
                slot => slot.Root.SetActive(false),
                slot => Destroy(slot.Root),
                false,
                PoolCapacity,
                PoolCapacity
            );
        }

        private DeathSlot BuildSlot()
        {
            var root = new GameObject("DeathVariant");
            root.transform.SetParent(transform, false);
            var body = VfxPrimitives.CreatePart(root.transform, PrimitiveType.Capsule, _material);
            var shards = new Transform[ShardCount];
            for (var index = 0; index < ShardCount; index++)
            {
                shards[index] = VfxPrimitives.CreatePart(root.transform, PrimitiveType.Cube, _material).transform;
            }

            return new DeathSlot(root, body, shards);
        }

        private sealed class DeathSlot
        {
            public DeathSlot(GameObject root, GameObject body, Transform[] shards)
            {
                Root = root;
                Body = body;
                BodyRenderer = body.GetComponent<Renderer>();
                Shards = shards;
                ShardRenderers = new Renderer[shards.Length];
                for (var index = 0; index < shards.Length; index++)
                {
                    ShardRenderers[index] = shards[index].GetComponent<Renderer>();
                }

                Block = new MaterialPropertyBlock();
            }

            public GameObject Root { get; }
            public GameObject Body { get; }
            public Renderer BodyRenderer { get; }
            public Transform[] Shards { get; }
            public Renderer[] ShardRenderers { get; }
            public MaterialPropertyBlock Block { get; }
            public DamageKind Kind { get; set; }
            public Color Color { get; set; }
            public float Duration { get; set; }
            public float Age { get; set; }
        }
    }
}
