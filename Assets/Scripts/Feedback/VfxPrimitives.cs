using UnityEngine;

namespace ALS.Feedback
{
    public static class VfxPrimitives
    {
        private static readonly int _colorId = Shader.PropertyToID("_Color");
        private static readonly int _baseColorId = Shader.PropertyToID("_BaseColor");

        public static Material CreateUnlitMaterial()
        {
            return new Material(Shader.Find("Sprites/Default"));
        }

        public static GameObject CreatePart(Transform parent, PrimitiveType type, Material material)
        {
            var part = GameObject.CreatePrimitive(type);
            SafeDestroy(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            part.GetComponent<Renderer>().sharedMaterial = material;
            return part;
        }

        public static void SetColor(Renderer renderer, MaterialPropertyBlock block, Color color)
        {
            if (renderer == null)
            {
                return;
            }

            block.SetColor(_colorId, color);
            block.SetColor(_baseColorId, color);
            renderer.SetPropertyBlock(block);
        }

        public static void SafeDestroy(Object target)
        {
            if (target == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(target);
                return;
            }

            Object.DestroyImmediate(target);
        }
    }
}
