using System.Collections.Generic;
using System.IO;
using System.Linq;
using ALS.Core;
using ALS.Game;
using ALS.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ALS.Editor
{
    public static class StoryMapBaker
    {
        private const float CellSize = 1.25f;
        private const float Margin = 130f;
        private const string SettingsPath = "Assets/Data/Navigation/NavSettings.asset";
        private const string SceneFolder = "Assets/Scenes/Story";

        [MenuItem("ALS/Story/Scan Chapter Maps")]
        public static void Bake()
        {
            foreach (var path in Directory.GetFiles(SceneFolder, "Ch*.unity"))
            {
                BakeChapter(path.Replace('\\', '/'));
            }

            AssetDatabase.Refresh();
        }

        private static void BakeChapter(string path)
        {
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            foreach (var chunk in Directory.GetFiles(path.Replace(".unity", string.Empty), "*.unity"))
            {
                EditorSceneManager.OpenScene(chunk.Replace('\\', '/'), OpenSceneMode.Additive);
            }

            Physics.SyncTransforms();
            var director = Object.FindAnyObjectByType<ChapterDirector>();
            var spots = director.Zones.Select(zone => zone.transform.position).ToList();
            spots.AddRange(director.Checkpoints.Select(checkpoint => checkpoint.transform.position));
            var grid = Scan(spots);
            var chapter = Path.GetFileName(path).Substring(2, 1);
            File.WriteAllText($"Assets/Resources/Story/map{chapter}.json", JsonUtility.ToJson(grid));
            Debug.Log($"MAP {chapter} {grid.Bounds()}");
        }

        private static MapGrid Scan(List<Vector3> spots)
        {
            var area = new Bounds(spots[0], Vector3.zero);
            foreach (var spot in spots)
            {
                area.Encapsulate(spot);
            }

            area.Expand(new Vector3(Margin * 2f, 0f, Margin * 2f));
            var width = Mathf.CeilToInt(area.size.x / CellSize);
            var height = Mathf.CeilToInt(area.size.z / CellSize);
            var origin = new Vector3(area.min.x, 0f, area.min.z);
            var settings = AssetDatabase.LoadAssetAtPath<NavSettings>(SettingsPath);
            var nav = new NavGrid(origin, CellSize, width, height);
            var layer = new FlowLayer(nav, settings.CrawlerRadius, settings.DirectRange);
            new GridBaker(settings).Bake(layer, area);
            var isOpen = Enumerable.Range(0, nav.Count).Select(cell => !nav.IsBlocked(cell)).ToArray();
            var seeds = spots.Select(spot => nav.NearestWalkable(nav.ToCell(spot)));
            var reached = MapFlood.Reachable(isOpen, width, seeds);
            return MapGrid.Pack(new Vector2(origin.x, origin.z), CellSize, width, reached);
        }
    }
}
