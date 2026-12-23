using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public static class AreaBrush
    {
        public const int MaxPoints = 48;
        private const float FullTurn = 360f;
        private const float GoldenAngle = 137.508f;
        private const float GoldenShare = 0.618034f;
        private const float InsetShare = 0.8f;

        public static int CountFor(BossArea area, float spacing)
        {
            var amount = area.Shape switch
            {
                BossShape.Lanes => area.Reach / spacing,
                BossShape.Dash => area.Reach / spacing,
                BossShape.Ring => 2f * Mathf.PI * area.Reach / spacing,
                BossShape.Cone => DiscAmount(area.Reach, spacing) * area.Width / FullTurn,
                _ => DiscAmount(area.Reach, spacing),
            };
            return Mathf.Clamp(Mathf.CeilToInt(amount), 1, MaxPoints);
        }

        public static Pose PoseAt(BossArea area, int index, int count)
        {
            var share = (index + 0.5f) / count;
            var scatter = Mathf.Repeat((index + 1) * GoldenShare, 1f) - 0.5f;
            return area.Shape switch
            {
                BossShape.Lanes => OnLane(area, share, scatter),
                BossShape.Dash => OnLane(area, share, scatter),
                BossShape.Ring => OnDisc(area, share * FullTurn, 1f),
                BossShape.Cone => OnDisc(area, scatter * area.Width * InsetShare, Mathf.Sqrt(share)),
                _ => OnDisc(area, index * GoldenAngle, Mathf.Sqrt(share) * InsetShare),
            };
        }

        private static float DiscAmount(float reach, float spacing)
        {
            return Mathf.PI * reach * reach / (spacing * spacing);
        }

        private static Pose OnLane(BossArea area, float share, float scatter)
        {
            var heading = Quaternion.LookRotation(area.Heading);
            var offset = new Vector3(scatter * area.Width * InsetShare, 0f, share * area.Reach);
            return new Pose(area.Origin + (heading * offset), heading);
        }

        private static Pose OnDisc(BossArea area, float degrees, float reachShare)
        {
            var heading = Quaternion.LookRotation(area.Heading) * Quaternion.AngleAxis(degrees, Vector3.up);
            return new Pose(area.Origin + (heading * Vector3.forward * (reachShare * area.Reach)), heading);
        }
    }
}
