using System;
using System.IO;
using UnityEditor;

namespace ALS.Editor.Art
{
    internal static class PbrTextureImporter
    {
        private const string TextureFolder = "Assets/Textures/PBR";
        private const int MobileTextureSize = 512;
        private const int AnisoLevel = 4;

        internal static void ConfigureAll()
        {
            if (!Directory.Exists(TextureFolder))
            {
                return;
            }

            foreach (var filePath in Directory.GetFiles(TextureFolder, "*.png"))
            {
                Configure(filePath.Replace('\\', '/'));
            }
        }

        private static void Configure(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            var isNormal = assetPath.EndsWith("_Normal.png", StringComparison.OrdinalIgnoreCase);
            var isAlbedo = assetPath.EndsWith("_Albedo.png", StringComparison.OrdinalIgnoreCase);
            var desiredType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            var androidSettings = importer.GetPlatformTextureSettings("Android");
            if (!NeedsReimport(importer, androidSettings, desiredType, isAlbedo))
            {
                return;
            }

            importer.textureType = desiredType;
            importer.sRGBTexture = isAlbedo;
            importer.mipmapEnabled = true;
            importer.anisoLevel = AnisoLevel;
            importer.maxTextureSize = MobileTextureSize;
            importer.textureCompression = TextureImporterCompression.Compressed;
            androidSettings.overridden = true;
            androidSettings.maxTextureSize = MobileTextureSize;
            androidSettings.format = TextureImporterFormat.ASTC_6x6;
            importer.SetPlatformTextureSettings(androidSettings);
            importer.SaveAndReimport();
        }

        private static bool NeedsReimport(
            TextureImporter importer,
            TextureImporterPlatformSettings androidSettings,
            TextureImporterType desiredType,
            bool isSrgb
        )
        {
            return importer.textureType != desiredType
                || importer.sRGBTexture != isSrgb
                || !importer.mipmapEnabled
                || importer.anisoLevel < AnisoLevel
                || importer.maxTextureSize != MobileTextureSize
                || importer.textureCompression != TextureImporterCompression.Compressed
                || !androidSettings.overridden
                || androidSettings.maxTextureSize != MobileTextureSize
                || androidSettings.format != TextureImporterFormat.ASTC_6x6;
        }
    }
}
