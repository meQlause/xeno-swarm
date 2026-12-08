using UnityEngine;

namespace ALS.Weapons
{
    public static class WeaponFallbackVisual
    {
        public static Transform Create(Transform parent, PrimitiveType shape, Vector3 scale, Color color)
        {
            var visual = GameObject.CreatePrimitive(shape);
            var collider = visual.GetComponent<Collider>();
            if (collider != null)
            {
                if (Application.isPlaying)
                {
                    Object.Destroy(collider);
                }
                else
                {
                    Object.DestroyImmediate(collider);
                }
            }

            visual.transform.SetParent(parent, false);
            visual.transform.localScale = scale;
            ApplyColor(visual.GetComponent<MeshRenderer>(), color);
            return visual.transform;
        }

        private static void ApplyColor(MeshRenderer renderer, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader == null || renderer == null)
            {
                return;
            }

            var material = new Material(shader);
            material.color = color;
            renderer.sharedMaterial = material;
        }
    }
}
