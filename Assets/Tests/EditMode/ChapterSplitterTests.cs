using System.IO;
using ALS.Editor.Streaming;
using ALS.Game;
using ALS.Streaming;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Tests.EditMode
{
    public class ChapterSplitterTests
    {
        private const string Folder = "Assets/Tests/TempSplit";

        private Scene _scene;
        private EditorBuildSettingsScene[] _buildScenes;
        private SplitTarget _target;

        [SetUp]
        public void BuildChapterScene()
        {
            _buildScenes = EditorBuildSettings.scenes;
            Directory.CreateDirectory(Folder);
            _scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var map = new GameObject("Ch9_Map");
            AddArea(map.transform, "A1", Vector3.zero);
            AddArea(map.transform, "A2", new Vector3(200f, 0f, 0f));
            var checkpoint = new GameObject("CP").AddComponent<Checkpoint>();
            checkpoint.transform.position = new Vector3(190f, 0f, 0f);
            var serialized = new SerializedObject(checkpoint);
            serialized.FindProperty("_id").stringValue = "cp9";
            serialized.ApplyModifiedProperties();
            var scenePath = $"{Folder}/Ch9_Test.unity";
            EditorSceneManager.SaveScene(_scene, scenePath);
            _target = new SplitTarget(_scene, $"{Folder}/Ch9_Test", $"{Folder}/Ch9_Layout.asset", false);
        }

        [TearDown]
        public void CleanUp()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorBuildSettings.scenes = _buildScenes;
            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [Test]
        public void DryRunChangesNothing()
        {
            var dry = new SplitTarget(_scene, _target.ScenesFolder, _target.LayoutPath, true);
            var log = ChapterSplitter.Run(dry);
            Assert.That(log, Has.Some.Contains("Would move A1"));
            Assert.IsFalse(File.Exists(dry.ScenePathOf("Ch9_Test_A1")));
            Assert.IsNull(AssetDatabase.LoadAssetAtPath<ChapterLayout>(dry.LayoutPath));
            Assert.AreEqual(2, AreaRoots.Find(AreaRoots.FindMap(_scene)).Count);
        }

        [Test]
        public void SplitMovesAreasAndWritesTheLayout()
        {
            ChapterSplitter.Run(_target);
            Assert.AreEqual(0, AreaRoots.Find(AreaRoots.FindMap(_scene)).Count);
            Assert.IsTrue(File.Exists(_target.ScenePathOf("Ch9_Test_A1")));
            Assert.IsTrue(File.Exists(_target.ScenePathOf("Ch9_Test_A2")));
            var layout = AssetDatabase.LoadAssetAtPath<ChapterLayout>(_target.LayoutPath);
            Assert.AreEqual(2, layout.Count);
            Assert.AreEqual("Ch9_Test_A2", layout.Area(1).SceneName);
            Assert.AreEqual(1, layout.AreaOfCheckpoint("cp9"));
            Assert.That(
                EditorBuildSettings.scenes,
                Has.Some.Matches<EditorBuildSettingsScene>(scene => scene.path == _target.ScenePathOf("Ch9_Test_A1"))
            );
        }

        [Test]
        public void SplittingTwiceChangesNothingTheSecondTime()
        {
            ChapterSplitter.Run(_target);
            var buildCount = EditorBuildSettings.scenes.Length;
            var log = ChapterSplitter.Run(_target);
            Assert.That(log, Has.Some.Contains("nothing to split"));
            Assert.AreEqual(buildCount, EditorBuildSettings.scenes.Length);
            Assert.AreEqual(2, AssetDatabase.LoadAssetAtPath<ChapterLayout>(_target.LayoutPath).Count);
        }

        [Test]
        public void SplitAddsAStreamerToTheMainScene()
        {
            ChapterSplitter.Run(_target);
            var streamer = Object.FindAnyObjectByType<ZoneStreamer>();
            Assert.IsNotNull(streamer);
            Assert.AreEqual(2, streamer.Layout.Count);
        }

        private static void AddArea(Transform map, string id, Vector3 position)
        {
            var root = new GameObject(id);
            root.transform.SetParent(map);
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.transform.SetParent(root.transform);
            cube.transform.position = position;
            cube.transform.localScale = new Vector3(100f, 1f, 100f);
        }
    }
}
