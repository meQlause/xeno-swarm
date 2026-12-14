using UnityEngine;

namespace ALS.Weapons
{
    public static class BoltStyleCatalog
    {
        private static readonly BoltVisualStyle _pistol = new BoltVisualStyle(
            new Color(0.22f, 0.95f, 1f, 1f),
            new Color(0.55f, 0.98f, 1f, 0.85f),
            new Vector3(0.75f, 0.75f, 1.05f),
            new Vector2(0.09f, 0.1f)
        ).WithMotion(180f, 18f, 0.12f);

        private static readonly BoltVisualStyle _rifle = new BoltVisualStyle(
            new Color(1f, 0.65f, 0.15f, 1f),
            new Color(1f, 0.82f, 0.35f, 0.9f),
            new Vector3(0.65f, 0.65f, 2.2f),
            new Vector2(0.11f, 0.13f)
        ).WithMotion(720f, 12f, 0.08f);

        private static readonly BoltVisualStyle _shotgun = new BoltVisualStyle(
            new Color(1f, 0.28f, 0.08f, 1f),
            new Color(1f, 0.55f, 0.18f, 0.85f),
            new Vector3(1.18f, 1.18f, 0.85f),
            new Vector2(0.16f, 0.07f)
        ).WithMotion(540f, 24f, 0.24f);

        private static readonly BoltVisualStyle _railgun = new BoltVisualStyle(
            new Color(0.8f, 0.97f, 1f, 1f),
            new Color(0.35f, 0.88f, 1f, 0.95f),
            new Vector3(0.9f, 0.9f, 4f),
            new Vector2(0.24f, 0.26f)
        ).WithMotion(1440f, 30f, 0.18f);

        private static readonly BoltVisualStyle _minigun = new BoltVisualStyle(
            new Color(1f, 0.92f, 0.32f, 1f),
            new Color(1f, 0.76f, 0.18f, 0.85f),
            new Vector3(0.55f, 0.55f, 1.75f),
            new Vector2(0.08f, 0.08f)
        )
            .WithMotion(1080f, 20f, 0.1f)
            .WithWobble(0.035f, 32f);

        private static readonly BoltVisualStyle _drone = new BoltVisualStyle(
            new Color(0.25f, 1f, 0.55f, 1f),
            new Color(0.45f, 1f, 0.78f, 0.85f),
            new Vector3(0.7f, 0.7f, 1.35f),
            new Vector2(0.1f, 0.14f)
        )
            .WithMotion(600f, 16f, 0.14f)
            .WithWobble(0.065f, 20f);

        private static readonly BoltVisualStyle _cryo = new BoltVisualStyle(
            new Color(0.45f, 0.92f, 1f, 1f),
            new Color(0.75f, 0.98f, 1f, 0.85f),
            new Vector3(1f, 1f, 1.25f),
            new Vector2(0.15f, 0.15f)
        ).WithMotion(420f, 14f, 0.16f);

        public static BoltVisualStyle For(string weaponId) =>
            weaponId switch
            {
                "rifle" => _rifle,
                "shotgun" => _shotgun,
                "railgun" => _railgun,
                "minigun" => _minigun,
                "drone" => _drone,
                "cryo" => _cryo,
                _ => _pistol,
            };

        public static Vector3 AnimatedScale(BoltVisualStyle style, float elapsed)
        {
            if (style.PulseAmount <= 0f || style.PulseSpeed <= 0f)
            {
                return style.Scale;
            }

            var pulse = 1f + (Mathf.Sin(elapsed * style.PulseSpeed) * style.PulseAmount);
            return new Vector3(style.Scale.x * pulse, style.Scale.y * pulse, style.Scale.z);
        }

        public static Vector3 AnimatedOffset(BoltVisualStyle style, float elapsed, float baseHeight)
        {
            if (style.WobbleRadius <= 0f || style.WobbleSpeed <= 0f)
            {
                return new Vector3(0f, baseHeight, 0f);
            }

            var angle = elapsed * style.WobbleSpeed;
            var offsetX = Mathf.Cos(angle) * style.WobbleRadius;
            var offsetY = baseHeight + (Mathf.Sin(angle) * style.WobbleRadius);
            return new Vector3(offsetX, offsetY, 0f);
        }

        public static Quaternion AnimatedRotation(BoltVisualStyle style, float elapsed) =>
            Quaternion.Euler(0f, 0f, elapsed * style.SpinSpeed);
    }
}
