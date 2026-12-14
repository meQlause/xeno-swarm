using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Art
{
    public sealed class PaletteUvNormalizer : AssetPostprocessor
    {
        private const string ModelFolder = "Assets/Models/";
        private const string PaletteFolder = "Assets/Materials/Palette";
        private const uint ImportVersion = 1;

        public override uint GetVersion() => ImportVersion;

        private static void NormalizeToMeters(Mesh mesh, Vector3 scale)
        {
            var uvs = mesh.uv;
            if (uvs.Length == 0)
            {
                return;
            }

            var metersPerUv = UvDensity.MetersPerUv(new UvSurface(mesh.vertices, uvs, mesh.triangles, scale));
            if (metersPerUv <= 0f)
            {
                return;
            }

            UvDensity.ScaleUvs(uvs, metersPerUv);
            mesh.uv = uvs;
        }

        private static Mesh SharedMeshOf(Renderer renderer)
        {
            if (renderer is SkinnedMeshRenderer skinned)
            {
                return skinned.sharedMesh;
            }

            return renderer.TryGetComponent<MeshFilter>(out var filter) ? filter.sharedMesh : null;
        }

        private static bool UsesOnlyPalette(Material[] materials, HashSet<string> paletteNames)
        {
            if (materials.Length == 0)
            {
                return false;
            }

            foreach (var material in materials)
            {
                if (material == null || !paletteNames.Contains(material.name))
                {
                    return false;
                }
            }

            return true;
        }

        private static HashSet<string> LoadPaletteNames()
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            if (!Directory.Exists(PaletteFolder))
            {
                return names;
            }

            foreach (var filePath in Directory.GetFiles(PaletteFolder, "*.mat"))
            {
                names.Add(Path.GetFileNameWithoutExtension(filePath));
            }

            return names;
        }

        private void OnPostprocessModel(GameObject root)
        {
            if (!assetPath.StartsWith(ModelFolder, StringComparison.Ordinal))
            {
                return;
            }

            var paletteNames = LoadPaletteNames();
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                var mesh = SharedMeshOf(renderer);
                if (mesh != null && UsesOnlyPalette(renderer.sharedMaterials, paletteNames))
                {
                    NormalizeToMeters(mesh, renderer.transform.lossyScale);
                }
            }
        }
    }
}
