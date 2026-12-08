using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Feedback
{
    public class AmbientEmitterPool : MonoBehaviour
    {
        private const int PoolCapacity = 24;
        private const int PartCount = 3;
        private const float SteamDuration = 0.65f;
        private const float SparkDuration = 0.24f;
        private const float RiseHeight = 2.4f;
        private const float DripHeight = 2.1f;

        private readonly List<AmbientSlot> _active = new List<AmbientSlot>(PoolCapacity);

        private ObjectPool<AmbientSlot> _pool;
        private Material _material;

        public void Spawn(AmbientPlacement placement)
        {
            EnsurePool();
            var slot = _pool.Get();
            slot.Root.transform.position = placement.Position;
            slot.Kind = placement.Kind;
            slot.Timer = new AmbientTimer(AmbientTimer.DefaultPeriodFor(placement.Kind), placement.Seed);
            slot.BurstAge = 0f;
            slot.Clock = (placement.Seed & 0xFF) * 0.03f;
            _active.Add(slot);
        }

        public void ClearAll()
        {
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                _pool.Release(_active[index]);
            }

            _active.Clear();
        }

        public void Tick(float deltaTime)
        {
            for (var index = 0; index < _active.Count; index++)
            {
                StepSlot(_active[index], deltaTime);
            }
        }

        private static void StepSlot(AmbientSlot slot, float deltaTime)
        {
            slot.Clock += deltaTime;
            var burst = slot.Timer.Tick(deltaTime);
            if (slot.Kind == AmbientKind.SmokeColumn || slot.Kind == AmbientKind.DrippingWater)
            {
                AnimateCycle(slot, ColorFor(slot.Kind), slot.Kind == AmbientKind.SmokeColumn);
            }
            else if (slot.Kind == AmbientKind.FlickeringFire || slot.Kind == AmbientKind.DriftingSpores)
            {
                AnimatePulse(slot, ColorFor(slot.Kind), slot.Kind == AmbientKind.FlickeringFire);
            }
            else
            {
                AnimateBurst(slot, deltaTime, burst, slot.Kind == AmbientKind.SteamVent);
            }
        }

        private static void AnimateCycle(AmbientSlot slot, Color baseColor, bool isRising)
        {
            var span = isRising ? RiseHeight : DripHeight;
            for (var index = 0; index < PartCount; index++)
            {
                var phase = Mathf.Repeat((slot.Clock / slot.Timer.Period) + (index / (float)PartCount), 1f);
                var height = isRising ? phase * span : (1f - phase) * span;
                var drift = Mathf.Sin((slot.Clock * 1.4f) + index) * (isRising ? 0.25f : 0.03f);
                slot.Parts[index].localPosition = new Vector3(drift, height, drift * 0.6f);
                slot.Parts[index].localScale = Vector3.one * (isRising ? Mathf.Lerp(0.18f, 0.48f, phase) : 0.09f);
                var color = baseColor;
                color.a = baseColor.a * (1f - phase);
                VfxPrimitives.SetColor(slot.Renderers[index], slot.Block, color);
            }
        }

        private static void AnimatePulse(AmbientSlot slot, Color baseColor, bool isFire)
        {
            var pulse = slot.Timer.Pulse01;
            var radius = isFire ? 0.14f : 0.7f;
            var speed = isFire ? 6f : 0.8f;
            var scale = isFire ? 0.16f + (pulse * 0.18f) : 0.08f + (pulse * 0.04f);
            var localScale = isFire ? new Vector3(scale, scale * 1.8f, scale) : Vector3.one * scale;
            var color = baseColor;
            color.a = baseColor.a * (0.55f + (0.45f * pulse));
            for (var index = 0; index < PartCount; index++)
            {
                var angle = (index / (float)PartCount) * Mathf.PI * 2f;
                var offsetX = Mathf.Cos((slot.Clock * speed) + angle) * radius;
                var offsetZ = Mathf.Sin((slot.Clock * speed) + angle) * radius;
                var height = isFire ? 0.22f + (pulse * 0.25f) : 0.9f + (Mathf.Sin(slot.Clock + index) * 0.35f);
                slot.Parts[index].localPosition = new Vector3(offsetX, height, offsetZ);
                slot.Parts[index].localScale = localScale;
                VfxPrimitives.SetColor(slot.Renderers[index], slot.Block, color);
            }
        }

        private static void AnimateBurst(AmbientSlot slot, float deltaTime, bool triggered, bool isSteam)
        {
            var duration = isSteam ? SteamDuration : SparkDuration;
            if (triggered)
            {
                slot.BurstAge = duration;
            }

            if (slot.BurstAge <= 0f)
            {
                HideParts(slot);
                return;
            }

            slot.BurstAge = Mathf.Max(0f, slot.BurstAge - deltaTime);
            var progress = 1f - (slot.BurstAge / duration);
            var color = ColorFor(slot.Kind);
            color.a *= 1f - progress;
            var spreadStep = (isSteam ? 0.22f : 0.38f) * progress;
            var scale =
                Vector3.one * (isSteam ? Mathf.Lerp(0.15f, 0.5f, progress) : Mathf.Lerp(0.22f, 0.04f, progress));
            for (var index = 0; index < PartCount; index++)
            {
                var spread = (index - 1) * spreadStep;
                var height = isSteam ? progress * 2.2f : 0.35f + (Mathf.Abs(index - 1) * 0.25f);
                slot.Parts[index].localPosition = new Vector3(spread, height, -spread * 0.5f);
                slot.Parts[index].localScale = scale;
                VfxPrimitives.SetColor(slot.Renderers[index], slot.Block, color);
            }
        }

        private static void HideParts(AmbientSlot slot)
        {
            for (var index = 0; index < PartCount; index++)
            {
                slot.Parts[index].localScale = Vector3.zero;
            }
        }

        private static Color ColorFor(AmbientKind kind)
        {
            return kind switch
            {
                AmbientKind.SmokeColumn => new Color(0.35f, 0.36f, 0.38f, 0.45f),
                AmbientKind.FlickeringFire => new Color(1f, 0.48f, 0.12f, 0.85f),
                AmbientKind.SteamVent => new Color(0.85f, 0.92f, 0.96f, 0.6f),
                AmbientKind.SparkingCable => new Color(0.55f, 0.92f, 1f, 0.95f),
                AmbientKind.DriftingSpores => new Color(0.52f, 0.88f, 0.62f, 0.65f),
                AmbientKind.DrippingWater => new Color(0.55f, 0.78f, 0.95f, 0.7f),
                _ => Color.white,
            };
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
            _pool = new ObjectPool<AmbientSlot>(
                BuildSlot,
                slot => slot.Root.SetActive(true),
                slot => slot.Root.SetActive(false),
                slot => Destroy(slot.Root),
                false,
                PoolCapacity,
                PoolCapacity
            );
        }

        private AmbientSlot BuildSlot()
        {
            var root = new GameObject("AmbientEmitter");
            root.transform.SetParent(transform, false);
            var parts = new Transform[PartCount];
            for (var index = 0; index < PartCount; index++)
            {
                parts[index] = VfxPrimitives.CreatePart(root.transform, PrimitiveType.Quad, _material).transform;
            }

            return new AmbientSlot(root, parts);
        }
    }
}
