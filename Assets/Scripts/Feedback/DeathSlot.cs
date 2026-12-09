using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Feedback
{
    internal sealed class DeathSlot
    {
        public DeathSlot(GameObject root, Transform visual, Transform[] parts, bool isFallback)
        {
            Root = root;
            Visual = visual;
            Parts = parts;
            IsFallback = isFallback;
            Block = new MaterialPropertyBlock();
            InitialPositions = new Vector3[parts.Length];
            for (var index = 0; index < parts.Length; index++)
            {
                InitialPositions[index] = parts[index].localPosition;
            }

            if (!isFallback)
            {
                return;
            }

            BodyRenderer = visual.GetComponent<Renderer>();
            PartRenderers = new Renderer[parts.Length];
            for (var index = 0; index < parts.Length; index++)
            {
                PartRenderers[index] = parts[index].GetComponent<Renderer>();
            }
        }

        public GameObject Root { get; }
        public Transform Visual { get; }
        public Transform[] Parts { get; }
        public Vector3[] InitialPositions { get; }
        public Renderer BodyRenderer { get; }
        public Renderer[] PartRenderers { get; }
        public MaterialPropertyBlock Block { get; }
        public bool IsFallback { get; }
        public ObjectPool<DeathSlot> Pool { get; set; }
        public DamageKind Kind { get; set; }
        public Color Color { get; set; }
        public float Duration { get; set; }
        public float Age { get; set; }
    }
}
