using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class GlowArt
    {
        public const string Folder = "Assets/Materials/Loot/";
        private const int TextureSize = 64;

        public static Texture2D RadialTexture()
        {
            return MakeTexture(
                "Glow_Radial.png",
                (across, along) => Mathf.Clamp01(1f - Mathf.Sqrt((across * across) + (along * along)))
            );
        }

        public static Texture2D BeamTexture()
        {
            return MakeTexture(
                "Glow_Beam.png",
                (across, along) => Mathf.Clamp01(1f - (Mathf.Abs(across) * 1.6f)) * Mathf.Clamp01(1f - Mathf.Abs(along))
            );
        }

        public static Material Emissive(string name, Color color)
        {
            var material = Load(name, Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color * 0.6f);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 2f);
            EditorUtility.SetDirty(material);
            return material;
        }

        public static Material Beam(string name, Color color, Texture2D texture, float stretch)
        {
            var material = Load(name, Shader.Find("ALS/GlowSprite"));
            material.SetTexture("_MainTex", texture);
            material.SetColor("_Tint", color * 1.4f);
            material.SetFloat("_Stretch", stretch);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material Load(string name, Shader shader)
        {
            var path = Folder + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            return material;
        }

        private static Texture2D MakeTexture(string file, Func<float, float, float> alpha)
        {
            var path = Folder + file;
            if (!File.Exists(path))
            {
                var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
                for (var row = 0; row < TextureSize; row++)
                {
                    for (var column = 0; column < TextureSize; column++)
                    {
                        var value = alpha(
                            (column / (TextureSize - 1f) * 2f) - 1f,
                            (row / (TextureSize - 1f) * 2f) - 1f
                        );
                        texture.SetPixel(column, row, new Color(1f, 1f, 1f, value * value));
                    }
                }

                File.WriteAllBytes(path, texture.EncodeToPNG());
                AssetDatabase.ImportAsset(path);
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
