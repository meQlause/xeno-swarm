using ALS.Core;
using UnityEngine;

namespace ALS.Feedback
{
    internal static class DeathVariantAnimator
    {
        private const float ShardSpeed = 3.2f;
        private const float ShardLift = 2.6f;
        private const float ShardGravity = 11f;
        private const float ShardScale = 0.22f;
        private const float PuddleRadius = 1.4f;
        private const float PuddleHeight = 0.04f;
        private const float PuddleMinScale = 0.4f;
        private const float PuddleSpreadSpeed = 3f;
        private const float FadeStart = 0.75f;
        private const float TwitchHz = 45f;
        private const float TwitchOffset = 0.14f;
        private const float ShockLift = 0.35f;
        private const float ShockShrink = 0.4f;

        public static void Configure(DeathSlot slot)
        {
            slot.Visual.localPosition = Vector3.zero;
            slot.Visual.localScale = Vector3.one;
            if (!slot.IsFallback)
            {
                ResetParts(slot, 1f);
                return;
            }

            var useShards = slot.Kind == DamageKind.Cryo || slot.Kind == DamageKind.Plasma;
            slot.Visual.gameObject.SetActive(!useShards);
            for (var index = 0; index < slot.Parts.Length; index++)
            {
                slot.Parts[index].gameObject.SetActive(useShards);
            }

            ResetParts(slot, ShardScale);
        }

        public static void Animate(DeathSlot slot)
        {
            var progress = Mathf.Clamp01(slot.Age / slot.Duration);
            if (!slot.IsFallback)
            {
                AnimatePrefab(slot, progress);
                return;
            }

            AnimateFallback(slot, progress);
        }

        private static void ResetParts(DeathSlot slot, float scale)
        {
            for (var index = 0; index < slot.Parts.Length; index++)
            {
                slot.Parts[index].localPosition = slot.InitialPositions[index];
                slot.Parts[index].localScale = Vector3.one * scale;
            }
        }

        private static void AnimatePrefab(DeathSlot slot, float progress)
        {
            if (slot.Kind == DamageKind.Cryo)
            {
                AnimatePrefabShards(slot, progress);
                return;
            }

            if (slot.Kind == DamageKind.Shock)
            {
                var jitter = Mathf.Sin(slot.Age * TwitchHz) * TwitchOffset;
                slot.Visual.localPosition = new Vector3(jitter, 0f, -jitter);
                slot.Visual.localScale = Vector3.one * (1f - (progress * ShockShrink));
                return;
            }

            if (slot.Kind == DamageKind.Acid)
            {
                var spread = Mathf.Lerp(PuddleMinScale, 1f, Mathf.Clamp01(progress * PuddleSpreadSpeed));
                var tail = progress > FadeStart ? 1f - ((progress - FadeStart) / (1f - FadeStart)) : 1f;
                slot.Visual.localScale = Vector3.one * (spread * tail);
                return;
            }

            slot.Visual.localScale = Vector3.one * (1f - progress);
        }

        private static void AnimatePrefabShards(DeathSlot slot, float progress)
        {
            var vertical = (ShardLift * slot.Age) - (0.5f * ShardGravity * slot.Age * slot.Age);
            var height = Mathf.Max(0f, vertical);
            var scale = Vector3.one * (1f - progress);
            for (var index = 0; index < slot.Parts.Length; index++)
            {
                var origin = slot.InitialPositions[index];
                var horizontal = new Vector3(origin.x, 0f, origin.z).normalized * (ShardSpeed * slot.Age);
                slot.Parts[index].localPosition = new Vector3(
                    origin.x + horizontal.x,
                    origin.y + height,
                    origin.z + horizontal.z
                );
                slot.Parts[index].localScale = scale;
            }
        }

        private static void AnimateFallback(DeathSlot slot, float progress)
        {
            if (slot.Kind == DamageKind.Cryo || slot.Kind == DamageKind.Plasma)
            {
                AnimateFallbackShards(slot, progress);
                return;
            }

            if (slot.Kind == DamageKind.Shock)
            {
                var jitter = Mathf.Sin(slot.Age * TwitchHz) * TwitchOffset;
                slot.Visual.localPosition = new Vector3(jitter, ShockLift, -jitter);
                slot.Visual.localScale = Vector3.one * (1f - (progress * ShockShrink));
            }
            else if (slot.Kind == DamageKind.Acid)
            {
                var spread = Mathf.Lerp(PuddleMinScale, PuddleRadius, Mathf.Clamp01(progress * PuddleSpreadSpeed));
                slot.Visual.localScale = new Vector3(spread, PuddleHeight, spread);
            }
            else
            {
                slot.Visual.localScale = Vector3.one * (1f - progress);
            }

            var color = slot.Color;
            color.a = 1f - progress;
            VfxPrimitives.SetColor(slot.BodyRenderer, slot.Block, color);
        }

        private static void AnimateFallbackShards(DeathSlot slot, float progress)
        {
            var color = slot.Color;
            color.a = 1f - progress;
            var vertical = (ShardLift * slot.Age) - (0.5f * ShardGravity * slot.Age * slot.Age);
            var height = Mathf.Max(0f, vertical);
            var scale = Vector3.one * (ShardScale * (1f - progress));
            for (var index = 0; index < slot.Parts.Length; index++)
            {
                var angle = (index / (float)slot.Parts.Length) * Mathf.PI * 2f;
                var horizontal = ShardSpeed * slot.Age;
                slot.Parts[index].localPosition = new Vector3(
                    Mathf.Cos(angle) * horizontal,
                    height,
                    Mathf.Sin(angle) * horizontal
                );
                slot.Parts[index].localScale = scale;
                VfxPrimitives.SetColor(slot.PartRenderers[index], slot.Block, color);
            }
        }
    }
}
