using UnityEngine;

namespace ALS.Editor
{
    public readonly struct HazardSpec
    {
        public HazardSpec(string name, Color color, PrimitiveType shape, HazardTuning tuning)
        {
            Name = name;
            Color = color;
            Shape = shape;
            Tuning = tuning;
        }

        public string Name { get; }

        public Color Color { get; }

        public PrimitiveType Shape { get; }

        public HazardTuning Tuning { get; }
    }
}
