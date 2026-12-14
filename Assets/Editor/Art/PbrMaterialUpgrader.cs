using System;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Art
{
    public static class PbrMaterialUpgrader
    {
        private const string TextureFolder = "Assets/Textures/PBR";
        private const string PaletteFolder = "Assets/Materials/Palette";
        private const string EnvironmentFolder = "Assets/Materials/Env";
        private const float GlowMetallic = 0.1f;
        private const float GlowSmoothness = 0.65f;

        private static readonly int _baseMapId = Shader.PropertyToID("_BaseMap");
        private static readonly int _bumpMapId = Shader.PropertyToID("_BumpMap");
        private static readonly int _bumpScaleId = Shader.PropertyToID("_BumpScale");
        private static readonly int _occlusionMapId = Shader.PropertyToID("_OcclusionMap");
        private static readonly int _occlusionStrengthId = Shader.PropertyToID("_OcclusionStrength");
        private static readonly int _metallicId = Shader.PropertyToID("_Metallic");
        private static readonly int _smoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int _surfaceId = Shader.PropertyToID("_Surface");
        private static readonly int _grungeStrengthId = Shader.PropertyToID("_GrungeStrength");
        private static readonly int _grimeStrengthId = Shader.PropertyToID("_GrimeStrength");
        private static readonly int _rootStrengthId = Shader.PropertyToID("_RootStrength");
        private static readonly int _tintVariationId = Shader.PropertyToID("_TintVariation");

        [MenuItem("ALS/Art/Upgrade PBR Materials & URP")]
        public static void ApplyAll()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            PbrTextureImporter.ConfigureAll();
            UpgradeFolder(PaletteFolder);
            UpgradeFolder(EnvironmentFolder);
            TerrainLayerUpgrader.UpgradeAll();
            UrpVolumeUpgrader.UpgradeAll();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void UpgradeFolder(string folder)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null || material.shader == null)
                {
                    continue;
                }

                if (IsGlowMaterial(material))
                {
                    UpgradeGlowMaterial(material, path);
                }
                else
                {
                    UpgradeByKind(material, path);
                }

                EditorUtility.SetDirty(material);
            }
        }

        private static void UpgradeByKind(Material material, string path)
        {
            if (IsVegetationMaterial(path))
            {
                UpgradeVegetationMaterial(material);
                return;
            }

            var preset = PbrSurfaceCatalog.ResolveMaterialPreset(material.name);
            if (path.StartsWith(EnvironmentFolder, StringComparison.Ordinal))
            {
                ApplyDetailTextures(material, preset);
                return;
            }

            if (material.HasProperty(_surfaceId) && material.GetFloat(_surfaceId) > 0.5f)
            {
                return;
            }

            ApplyDetailTextures(material, preset);
            material.SetFloat(_metallicId, preset.Metallic);
            material.SetFloat(_smoothnessId, preset.Smoothness);
        }

        private static void UpgradeGlowMaterial(Material material, string path)
        {
            if (path.StartsWith(PaletteFolder, StringComparison.Ordinal) && !IsVegetationMaterial(path))
            {
                material.SetFloat(_metallicId, GlowMetallic);
                material.SetFloat(_smoothnessId, GlowSmoothness);
            }
        }

        private static bool IsVegetationMaterial(string path) =>
            path.Contains("/Veg/", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith("_Sway.mat", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith("_SwayTree.mat", StringComparison.OrdinalIgnoreCase);

        private static void UpgradeVegetationMaterial(Material material)
        {
            ApplyDetailTextures(material, PbrSurfaceCatalog.ResolveVegetationPreset(material.name));
            RaiseFloat(material, _rootStrengthId, 0.72f);
            RaiseFloat(material, _tintVariationId, 0.24f);
            RaiseFloat(material, _grungeStrengthId, 0.82f);
            RaiseFloat(material, _grimeStrengthId, 0.55f);
            RaiseFloat(material, _smoothnessId, 0.24f);
        }

        private static void ApplyDetailTextures(Material material, PbrSurfacePreset preset)
        {
            var albedo = LoadTexture(preset.AlbedoName);
            if (material.HasProperty(_baseMapId))
            {
                if (albedo != null)
                {
                    material.SetTexture(_baseMapId, albedo);
                }

                material.SetTextureScale(_baseMapId, Vector2.one / preset.TileMeters);
            }

            ApplyNormalMap(material, preset);
            var occlusion = LoadTexture(preset.OcclusionName);
            if (occlusion != null && material.HasProperty(_occlusionMapId))
            {
                material.SetTexture(_occlusionMapId, occlusion);
                material.SetFloat(_occlusionStrengthId, preset.OcclusionStrength);
                material.EnableKeyword("_OCCLUSIONMAP");
            }
        }

        private static void ApplyNormalMap(Material material, PbrSurfacePreset preset)
        {
            var normalMap = LoadTexture(preset.TextureName);
            if (normalMap != null && material.HasProperty(_bumpMapId))
            {
                material.SetTexture(_bumpMapId, normalMap);
                material.SetFloat(_bumpScaleId, preset.BumpScale);
                material.EnableKeyword("_NORMALMAP");
            }
        }

        private static void RaiseFloat(Material material, int propertyId, float minimum)
        {
            if (material.HasProperty(propertyId) && material.GetFloat(propertyId) < minimum)
            {
                material.SetFloat(propertyId, minimum);
            }
        }

        private static bool IsGlowMaterial(Material material) =>
            material.IsKeywordEnabled("_EMISSION")
            || material.name.StartsWith("Glow_", StringComparison.OrdinalIgnoreCase);

        private static Texture2D LoadTexture(string textureName) =>
            string.IsNullOrEmpty(textureName)
                ? null
                : AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureFolder}/{textureName}");
    }
}
