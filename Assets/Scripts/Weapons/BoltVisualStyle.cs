using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct BoltVisualStyle
    {
        public BoltVisualStyle(Color coreColor, Color trailColor, Vector3 scale, Vector2 trail)
        {
            CoreColor = coreColor;
            TrailColor = trailColor;
            Scale = scale;
            TrailWidth = trail.x;
            TrailTime = trail.y;
            PulseSpeed = 0f;
            PulseAmount = 0f;
            WobbleRadius = 0f;
            WobbleSpeed = 0f;
            SpinSpeed = 0f;
        }

        private BoltVisualStyle(BoltVisualStyle source, Vector4 motion, float spinSpeed)
        {
            CoreColor = source.CoreColor;
            TrailColor = source.TrailColor;
            Scale = source.Scale;
            TrailWidth = source.TrailWidth;
            TrailTime = source.TrailTime;
            PulseSpeed = motion.x;
            PulseAmount = motion.y;
            WobbleRadius = motion.z;
            WobbleSpeed = motion.w;
            SpinSpeed = spinSpeed;
        }

        public Color CoreColor { get; }

        public Color TrailColor { get; }

        public Vector3 Scale { get; }

        public float TrailWidth { get; }

        public float TrailTime { get; }

        public float SpinSpeed { get; }

        public float PulseSpeed { get; }

        public float PulseAmount { get; }

        public float WobbleRadius { get; }

        public float WobbleSpeed { get; }

        public BoltVisualStyle WithMotion(float spinSpeed, float pulseSpeed, float pulseAmount) =>
            new BoltVisualStyle(this, new Vector4(pulseSpeed, pulseAmount, WobbleRadius, WobbleSpeed), spinSpeed);

        public BoltVisualStyle WithWobble(float wobbleRadius, float wobbleSpeed) =>
            new BoltVisualStyle(this, new Vector4(PulseSpeed, PulseAmount, wobbleRadius, wobbleSpeed), SpinSpeed);
    }
}
