using System;
using System.Collections.Generic;

namespace ALS.Core
{
    public readonly struct BossCue
    {
        public BossCue(BossCueKind kind, int lookIndex, float seconds, float speed)
            : this(kind, (lookIndex, seconds, speed), Array.Empty<BossArea>()) { }

        public BossCue(
            BossCueKind kind,
            (int LookIndex, float Seconds, float Speed) pace,
            IReadOnlyList<BossArea> areas
        )
        {
            Kind = kind;
            LookIndex = pace.LookIndex;
            Seconds = pace.Seconds;
            Speed = pace.Speed;
            Areas = areas;
        }

        public BossCueKind Kind { get; }

        public int LookIndex { get; }

        public float Seconds { get; }

        public float Speed { get; }

        public IReadOnlyList<BossArea> Areas { get; }
    }
}
