using UnityEngine;

namespace ALS.Feedback
{
    internal sealed class AmbientSlot
    {
        public AmbientSlot(GameObject root, Transform[] parts)
        {
            Root = root;
            Parts = parts;
            Renderers = new Renderer[parts.Length];
            for (var index = 0; index < parts.Length; index++)
            {
                Renderers[index] = parts[index].GetComponent<Renderer>();
            }

            Block = new MaterialPropertyBlock();
        }

        public GameObject Root { get; }
        public Transform[] Parts { get; }
        public Renderer[] Renderers { get; }
        public MaterialPropertyBlock Block { get; }
        public AmbientKind Kind { get; set; }
        public AmbientTimer Timer { get; set; }
        public float BurstAge { get; set; }
        public float Clock { get; set; }
    }
}
