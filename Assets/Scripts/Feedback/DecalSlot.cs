using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Feedback
{
    internal sealed class DecalSlot
    {
        public DecalSlot(GameObject root, Renderer fallbackRenderer)
        {
            Root = root;
            FallbackRenderer = fallbackRenderer;
            Block = fallbackRenderer != null ? new MaterialPropertyBlock() : null;
        }

        public GameObject Root { get; }
        public Renderer FallbackRenderer { get; }
        public MaterialPropertyBlock Block { get; }
        public bool IsFallback => FallbackRenderer != null;
        public ObjectPool<DecalSlot> Pool { get; set; }
        public Color BaseColor { get; set; }
        public Vector3 BaseScale { get; set; }
        public float Age { get; set; }
    }
}
