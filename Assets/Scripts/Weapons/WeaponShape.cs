using System.Collections.Generic;
using UnityEngine;

namespace ALS.Weapons
{
    public class WeaponShape
    {
        private const int CornerCount = 8;

        private static readonly int _baseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int _emissionId = Shader.PropertyToID("_EmissionColor");
        private static readonly int _metallicId = Shader.PropertyToID("_Metallic");

        private readonly List<WeaponPart> _parts = new List<WeaponPart>();
        private Vector3 _lowest = Vector3.positiveInfinity;
        private Vector3 _highest = Vector3.negativeInfinity;

        public WeaponShape(GameObject model)
        {
            var toPortrait = BarrelToTheRight() * model.transform.worldToLocalMatrix;
            var renderers = new List<Renderer>();
            var materials = new List<Material>();
            model.GetComponentsInChildren(true, renderers);
            foreach (var part in renderers)
            {
                var mesh = MeshOf(part);
                if (mesh != null)
                {
                    part.GetSharedMaterials(materials);
                    AddParts(mesh, materials, toPortrait * part.transform.localToWorldMatrix);
                }
            }
        }

        public IReadOnlyList<WeaponPart> Parts => _parts;

        public Vector3 Center => (_lowest + _highest) * 0.5f;

        public Vector3 Size => _highest - _lowest;

        private static Matrix4x4 BarrelToTheRight()
        {
            var turn = Matrix4x4.zero;
            turn.m02 = 1f;
            turn.m11 = 1f;
            turn.m20 = 1f;
            turn.m33 = 1f;
            return turn;
        }

        private static Mesh MeshOf(Renderer part)
        {
            if (part is SkinnedMeshRenderer skinned)
            {
                return skinned.sharedMesh;
            }

            return part.TryGetComponent<MeshFilter>(out var filter) ? filter.sharedMesh : null;
        }

        private static MaterialPropertyBlock LookOf(Material material)
        {
            var look = new MaterialPropertyBlock();
            look.SetVector(_baseColorId, material.GetColor(_baseColorId).linear);
            look.SetVector(_emissionId, material.GetColor(_emissionId));
            look.SetFloat(_metallicId, material.GetFloat(_metallicId));
            return look;
        }

        private void AddParts(Mesh mesh, List<Material> materials, Matrix4x4 place)
        {
            var count = Mathf.Min(mesh.subMeshCount, materials.Count);
            for (var index = 0; index < count; index++)
            {
                _parts.Add(new WeaponPart(mesh, index, place, LookOf(materials[index])));
            }

            Enclose(mesh.bounds, place);
        }

        private void Enclose(Bounds bounds, Matrix4x4 place)
        {
            for (var index = 0; index < CornerCount; index++)
            {
                var side = new Vector3((index & 1) - 0.5f, ((index >> 1) & 1) - 0.5f, (index >> 2) - 0.5f);
                var corner = place.MultiplyPoint3x4(bounds.center + Vector3.Scale(bounds.size, side));
                _lowest = Vector3.Min(_lowest, corner);
                _highest = Vector3.Max(_highest, corner);
            }
        }
    }
}
