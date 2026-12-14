using System.IO;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Art
{
    internal static class ContactShadowAssets
    {
        private const string TexturePath = "Assets/Textures/FX/ContactShadow.png";
        private const string MaterialPath = "Assets/Materials/FX/ContactShadow.mat";
        private const int TextureSize = 128;
        private const float ShadowOpacity = 0.62f;
        private const float TransparentSurface = 1f;

        internal static Material LoadOrCreateMaterial()
        {
            var texture = LoadOrCreateTexture();
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                EnsureFolder(MaterialPath);
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", new Color(0f, 0f, 0f, ShadowOpacity));
            material.SetFloat("_Surface", TransparentSurface);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent - 10;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Texture2D LoadOrCreateTexture()
        {
            if (!File.Exists(TexturePath))
            {
                EnsureFolder(TexturePath);
                File.WriteAllBytes(TexturePath, BuildBlob().EncodeToPNG());
                AssetDatabase.ImportAsset(TexturePath);
                ConfigureImporter();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);
        }

        private static void EnsureFolder(string assetPath)
        {
            var folder = Path.GetDirectoryName(assetPath).Replace('\\', '/');
            if (!AssetDatabase.IsValidFolder(folder))
            {
                AssetDatabase.CreateFolder(Path.GetDirectoryName(folder).Replace('\\', '/'), Path.GetFileName(folder));
            }
        }

        private static Texture2D BuildBlob()
        {
            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            var half = (TextureSize - 1) * 0.5f;
            for (var row = 0; row < TextureSize; row++)
            {
                for (var column = 0; column < TextureSize; column++)
                {
                    var radius = new Vector2(column - half, row - half).magnitude / half;
                    texture.SetPixel(column, row, new Color(1f, 1f, 1f, ContactShadowShape.AlphaAt(radius)));
                }
            }

            texture.Apply();
            return texture;
        }

        private static void ConfigureImporter()
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = true;
            importer.SaveAndReimport();
        }
    }
}
