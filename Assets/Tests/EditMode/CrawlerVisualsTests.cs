using ALS.Core;
using ALS.Enemies;
using ALS.Game;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class CrawlerVisualsTests
    {
        private const string CrawlerControllerPath = "Assets/Animation/Enemies/XenoCrawler.controller";

        private CrawlerFeelData _feel;
        private EnemyData _data;
        private GameObject _root;
        private Animator _baseAnimator;
        private Renderer _baseRenderer;
        private Transform _armature;
        private CrawlerVisuals _visuals;
        private GameObject _skinPrefab;

        [SetUp]
        public void SetUp()
        {
            _feel = ScriptableObject.CreateInstance<CrawlerFeelData>();
            _data = ScriptableObject.CreateInstance<EnemyData>();
            using var serialized = new SerializedObject(_data);
            serialized.FindProperty("_feel").objectReferenceValue = _feel;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            _root = new GameObject("CrawlerRoot");
            _baseAnimator = _root.AddComponent<Animator>();
            _baseAnimator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                CrawlerControllerPath
            );
            _baseRenderer = _root.AddComponent<MeshRenderer>();
            _armature = new GameObject("Armature").transform;
            _armature.SetParent(_root.transform, false);
            _visuals = new CrawlerVisuals(_baseAnimator, _baseRenderer, _armature, _data);
        }

        [TearDown]
        public void TearDown()
        {
            if (_skinPrefab != null)
            {
                Object.DestroyImmediate(_skinPrefab);
            }

            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_data);
            Object.DestroyImmediate(_feel);
        }

        [Test]
        public void ShowModelWithControllerUsesSkinAnimatorAndRestoresBaseOnCrawler()
        {
            _skinPrefab = new GameObject("SpitterSkin");
            var prefabAnimator = _skinPrefab.AddComponent<Animator>();
            prefabAnimator.runtimeAnimatorController = _baseAnimator.runtimeAnimatorController;
            prefabAnimator.applyRootMotion = true;
            _skinPrefab.AddComponent<MeshRenderer>();

            var spawner = new PrefabSpawner();
            _visuals.ShowModel(StoryEnemyKind.Spitter, _skinPrefab, spawner);

            var spawnedAnimator = _armature.GetComponentInChildren<Animator>();
            Assert.IsFalse(_baseAnimator.enabled);
            Assert.IsFalse(_baseRenderer.enabled);
            Assert.IsNotNull(spawnedAnimator);
            Assert.IsTrue(spawnedAnimator.enabled);
            Assert.IsFalse(spawnedAnimator.applyRootMotion);

            _visuals.Begin(7f, CrawlerVariation.Roll(new UnityRandomSource(), _feel));
            Assert.AreEqual(7f / _feel.ClipSpeed, spawnedAnimator.speed, 0.001f);

            _visuals.Tick(0.02f, 7f, true);
            Assert.AreEqual(0f, spawnedAnimator.speed);

            _visuals.ShowModel(StoryEnemyKind.Crawler, null, spawner);
            Assert.IsTrue(_baseAnimator.enabled);
            Assert.IsTrue(_baseRenderer.enabled);
            Assert.IsFalse(spawnedAnimator.gameObject.activeSelf);
        }

        [Test]
        public void ShowModelWithoutControllerFallsBackToBaseAnimator()
        {
            _skinPrefab = new GameObject("NoControllerSkin");
            _skinPrefab.AddComponent<MeshRenderer>();

            _visuals.ShowModel(StoryEnemyKind.Burrower, _skinPrefab, new PrefabSpawner());

            Assert.IsTrue(_baseAnimator.enabled);
            Assert.IsFalse(_baseRenderer.enabled);
        }
    }
}
