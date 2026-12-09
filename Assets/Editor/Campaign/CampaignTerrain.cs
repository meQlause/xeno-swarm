using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    internal static class CampaignTerrain
    {
        internal static Terrain Create(CampaignSceneData plan, Terrain original)
        {
            var assetPath = $"{plan.DataFolder}/Terrain.asset";
            var data = AssetDatabase.LoadAssetAtPath<TerrainData>(assetPath);
            if (data == null)
            {
                data = new TerrainData();
                AssetDatabase.CreateAsset(data, assetPath);
            }

            data.heightmapResolution = plan.Resolution;
            data.size = plan.Size;
            data.terrainLayers = original.terrainData.terrainLayers;
            data.alphamapResolution = 256;
            data.baseMapResolution = 512;
            var raw = File.ReadAllBytes($"Builds/Campaign/{plan.Prefix}.raw");
            var heights = new float[plan.Resolution, plan.Resolution];
            Buffer.BlockCopy(raw, 0, heights, 0, raw.Length);
            data.SetHeights(0, 0, heights);
            var patches = Paint(data, plan.Index);
            data.SetAlphamaps(0, 0, patches);
            EditorUtility.SetDirty(data);
            original.terrainData = data;
            original.GetComponent<TerrainCollider>().terrainData = data;
            original.transform.position = plan.Origin;
            original.Flush();
            return original;
        }

        internal static Vector3 Ground(Terrain terrain, Vector3 point, float offset = 0f)
        {
            point.y = terrain.SampleHeight(point) + terrain.transform.position.y + offset;
            return point;
        }

        private static float[,,] Paint(TerrainData data, int chapter)
        {
            var resolution = data.alphamapResolution;
            var layers = data.terrainLayers;
            var pixels = new float[resolution, resolution, layers.Length];
            var target = BaseLayer(layers, chapter);
            var rock = Array.FindIndex(layers, layer => layer.name.Contains("Rock", StringComparison.Ordinal));
            for (var row = 0; row < resolution; row++)
            {
                for (var column = 0; column < resolution; column++)
                {
                    SetPixel(data, pixels, new Vector2Int(column, row), new Vector2Int(target, Mathf.Max(rock, 0)));
                }
            }

            return pixels;
        }

        private static int BaseLayer(TerrainLayer[] layers, int chapter)
        {
            var key = chapter switch
            {
                2 or 4 => "Sand",
                6 => "Rock",
                5 or 8 => "Violet",
                _ => "Dark",
            };
            return Mathf.Max(0, Array.FindIndex(layers, layer => layer.name.Contains(key, StringComparison.Ordinal)));
        }

        private static void SetPixel(TerrainData data, float[,,] pixels, Vector2Int cell, Vector2Int layers)
        {
            var divisor = data.alphamapResolution - 1f;
            var slope = data.GetSteepness(cell.x / divisor, cell.y / divisor);
            var rockWeight = Mathf.InverseLerp(14f, 36f, slope);
            var variation = Mathf.PerlinNoise(cell.x * 0.11f, cell.y * 0.11f) * 0.32f;
            rockWeight = Mathf.Clamp01(rockWeight + variation);
            pixels[cell.y, cell.x, layers.x] = 1f - rockWeight;
            pixels[cell.y, cell.x, layers.y] += rockWeight;
        }
    }
}
