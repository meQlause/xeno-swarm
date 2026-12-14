using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Art
{
    internal static class TerrainLayerUpgrader
    {
        private const string TextureFolder = "Assets/Textures/PBR";
        private const string TerrainFolder = "Assets/Materials/Terrain";
        private const int MobileTextureSize = 512;
        private const float DefaultNormalScale = 0.75f;

        internal static void UpgradeAll()
        {
            ConfigureTerrainTextures();
            UpgradeLayers();
            UpgradeGroundPalette();
        }

        private static void UpgradeGroundPalette()
        {
            BindGroundMaterial("Assets/Materials/Palette/Ground_Dark.mat", TerrainFolder + "/Terrain_Dark.png");
            BindGroundMaterial("Assets/Materials/Palette/Ground_Sand.mat", TerrainFolder + "/Terrain_Sand.png");
            BindGroundMaterial("Assets/Materials/Palette/Rock_Cliff.mat", TerrainFolder + "/Terrain_Rock.png");
        }

        private static void BindGroundMaterial(string materialPath, string diffusePath)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            var diffuse = AssetDatabase.LoadAssetAtPath<Texture2D>(diffusePath);
            if (material == null || diffuse == null || !material.HasProperty("_BaseMap"))
            {
                return;
            }

            material.SetTexture("_BaseMap", diffuse);
            material.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(material);
        }

        private static void ConfigureTerrainTextures()
        {
            if (!Directory.Exists(TerrainFolder))
            {
                return;
            }

            foreach (var filePath in Directory.GetFiles(TerrainFolder, "Terrain_*.png"))
            {
                ConfigureDiffuseTexture(filePath.Replace('\\', '/'));
            }
        }

        private static void ConfigureDiffuseTexture(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            var androidSettings = importer.GetPlatformTextureSettings("Android");
            if (!NeedsDiffuseReimport(importer, androidSettings))
            {
                return;
            }

            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.mipmapEnabled = true;
            importer.anisoLevel = 4;
            importer.maxTextureSize = MobileTextureSize;
            importer.textureCompression = TextureImporterCompression.Compressed;
            androidSettings.overridden = true;
            androidSettings.maxTextureSize = MobileTextureSize;
            androidSettings.format = TextureImporterFormat.ASTC_6x6;
            importer.SetPlatformTextureSettings(androidSettings);
            importer.SaveAndReimport();
        }

        private static bool NeedsDiffuseReimport(
            TextureImporter importer,
            TextureImporterPlatformSettings androidSettings
        )
        {
            return importer.textureType != TextureImporterType.Default
                || !importer.sRGBTexture
                || !importer.mipmapEnabled
                || importer.anisoLevel < 4
                || importer.maxTextureSize != MobileTextureSize
                || importer.textureCompression != TextureImporterCompression.Compressed
                || !androidSettings.overridden
                || androidSettings.maxTextureSize != MobileTextureSize
                || androidSettings.format != TextureImporterFormat.ASTC_6x6;
        }

        private static void UpgradeLayers()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:TerrainLayer", new[] { TerrainFolder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var layer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
                if (layer != null)
                {
                    UpgradeLayer(layer);
                }
            }
        }

        private static void UpgradeLayer(TerrainLayer layer)
        {
            var diffuseName = ResolveDiffuseName(layer.name);
            var diffuse = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TerrainFolder}/{diffuseName}");
            if (diffuse != null)
            {
                layer.diffuseTexture = diffuse;
            }

            var normalName = PbrSurfaceCatalog.ResolveTerrainNormalName(layer.name);
            var normalMap = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureFolder}/{normalName}");
            if (normalMap != null)
            {
                layer.normalMapTexture = normalMap;
                layer.normalScale = DefaultNormalScale;
            }

            layer.tileSize = ResolveTileSize(layer.name);
            EditorUtility.SetDirty(layer);
        }

        private static string ResolveDiffuseName(string layerName)
        {
            if (layerName.Contains("Rock", StringComparison.OrdinalIgnoreCase))
            {
                return "Terrain_Rock.png";
            }

            if (layerName.Contains("Violet", StringComparison.OrdinalIgnoreCase))
            {
                return "Terrain_Violet.png";
            }

            if (layerName.Contains("Sand", StringComparison.OrdinalIgnoreCase))
            {
                return "Terrain_Sand.png";
            }

            return "Terrain_Dark.png";
        }

        private static Vector2 ResolveTileSize(string layerName)
        {
            if (layerName.Contains("Rock", StringComparison.OrdinalIgnoreCase))
            {
                return new Vector2(8f, 8f);
            }

            return new Vector2(10f, 10f);
        }
    }
}
