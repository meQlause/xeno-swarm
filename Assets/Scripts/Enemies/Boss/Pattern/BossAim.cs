using System.Collections.Generic;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public static class BossAim
    {
        private const float FullTurn = 360f;

        public static void Fill(List<BossArea> areas, BossMove move, BossSight sight, IRandomSource random)
        {
            areas.Clear();
            switch (move.Shape)
            {
                case BossShape.Lanes:
                    FillLanes(areas, move, sight, random);
                    break;
                case BossShape.Rain:
                    FillRain(areas, move, sight, random);
                    break;
                case BossShape.Volley:
                case BossShape.Summon:
                case BossShape.Blink:
                    break;
                default:
                    var origin = move.AimsAtTarget ? sight.Target : sight.Origin;
                    var reach = move.Shape == BossShape.Ring ? move.Width : move.Reach;
                    areas.Add(new BossArea(move.Shape, origin, sight.Heading, new Vector2(move.Width, reach)));
                    break;
            }
        }

        public static Vector3 Rotate(Vector3 heading, float degrees)
        {
            return Quaternion.AngleAxis(degrees, Vector3.up) * heading;
        }

        public static float FanAngle(int index, float spread)
        {
            var step = (index + 1) / 2;
            return index % 2 == 0 ? -step * spread : step * spread;
        }

        private static void FillLanes(List<BossArea> areas, BossMove move, BossSight sight, IRandomSource random)
        {
            var turn = move.AimsAtTarget ? random.NextValue() * FullTurn : 0f;
            for (var index = 0; index < move.Count; index++)
            {
                var heading = Rotate(sight.Heading, turn + FanAngle(index, move.Spread));
                var origin = move.AimsAtTarget ? sight.Target - (heading * (move.Reach * 0.5f)) : sight.Origin;
                areas.Add(new BossArea(BossShape.Lanes, origin, heading, new Vector2(move.Width, move.Reach)));
            }
        }

        private static void FillRain(List<BossArea> areas, BossMove move, BossSight sight, IRandomSource random)
        {
            var center = sight.Target;
            for (var index = 0; index < move.Count; index++)
            {
                areas.Add(new BossArea(BossShape.Circle, center, sight.Heading, new Vector2(0f, move.Reach)));
                var direction = Rotate(Vector3.forward, random.NextValue() * FullTurn);
                center = sight.Target + (direction * (random.NextValue() * move.Width));
            }
        }
    }
}
