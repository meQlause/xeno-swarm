using System.Collections.Generic;
using System.Reflection;
using ALS.Core;
using ALS.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Tests.EditMode
{
    public class HudLayoutTests
    {
        private const string HudPrefabPath = "Assets/UI/Prefabs/HUD.prefab";
        private const string JoysticksPrefabPath = "Assets/UI/Prefabs/Joysticks.prefab";
        private const string StoryUiPrefabPath = "Assets/UI/Prefabs/Story/StoryUi.prefab";

        private readonly List<GameObject> _created = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            _created.ForEach(Object.DestroyImmediate);
            _created.Clear();
        }

        [Test]
        public void TopRightElementsDoNotOverlapInStandardAndSafeArea()
        {
            var pauseRect = (RectTransform)Load(HudPrefabPath).transform.Find("SafeArea/PauseButton");
            var countersRect = (RectTransform)Load(StoryUiPrefabPath).transform.Find("Hud/Counters");
            var radar = RadarHudView.Create(CreateRoot());
            AssertTopRightClear(new Rect(0f, 0f, 1920f, 1080f), pauseRect, countersRect, radar);
            AssertTopRightClear(new Rect(120f, 40f, 2160f, 1020f), pauseRect, countersRect, radar);
        }

        [Test]
        public void JoysticksUseCenterAnchors()
        {
            var root = Load(JoysticksPrefabPath).transform;
            var center = new Vector2(0.5f, 0.5f);
            Assert.AreEqual(center, ((RectTransform)root.Find("MoveBase")).anchorMin);
            Assert.AreEqual(center, ((RectTransform)root.Find("MoveKnob")).anchorMin);
            Assert.AreEqual(center, ((RectTransform)root.Find("AimBase")).anchorMin);
            Assert.AreEqual(center, ((RectTransform)root.Find("AimKnob")).anchorMin);
        }

        [Test]
        public void BottomRightThumbArcAndWeaponCardDoNotOverlap()
        {
            var hud = Load(HudPrefabPath).transform;
            var joy = Load(JoysticksPrefabPath).transform;
            var story = Load(StoryUiPrefabPath).transform;
            var root = CreateRoot();
            var weapon = StoryWeaponHudView.Create(root);
            var extras = ExtrasHudView.Create(root);
            var targets = new[]
            {
                (RectTransform)joy.Find("AimBase"),
                (RectTransform)hud.Find("SafeArea/DodgeButton"),
                (RectTransform)hud.Find("SafeArea/JumpButton"),
                (RectTransform)story.Find("Hud/Active"),
                (RectTransform)story.Find("Hud/Medkit"),
                (RectTransform)story.Find("Hud/MeleeButton"),
                (RectTransform)extras.transform.Find("GrenadeButton"),
                (RectTransform)weapon.transform,
            };
            AssertBottomRightClear(new Rect(0f, 0f, 1920f, 1080f), targets);
            AssertBottomRightClear(new Rect(120f, 40f, 2160f, 1020f), targets);
        }

        [Test]
        public void TopLeftVitalsAndBuffsStackCleanlyWithoutOverlap()
        {
            var root = CreateRoot();
            var vitals = StoryVitalsView.Create(root);
            var extras = ExtrasHudView.Create(root);
            var safeArea = new Rect(0f, 0f, 1920f, 1080f);
            var rects = new[]
            {
                RectInRoot((RectTransform)vitals.transform, safeArea),
                RectInRoot((RectTransform)extras.transform.Find("Buff0"), safeArea),
                RectInRoot((RectTransform)extras.transform.Find("Buff1"), safeArea),
                RectInRoot((RectTransform)extras.transform.Find("Buff2"), safeArea),
            };

            extras.SetBuff(BuffKind.Overdrive, 5f);
            Assert.AreEqual(new Vector2(0f, 1f), ((RectTransform)extras.transform.Find("Buff0")).pivot);
            AssertAllDisjoint(rects, safeArea);
        }

        [Test]
        public void StoryWeaponHudViewUpdatesCategoryReloadProgressAndEvents()
        {
            var view = StoryWeaponHudView.Create(CreateRoot());
            var category = view.transform.Find("Border/Card/Category").GetComponent<TMP_Text>();
            var reloadRoot = view.transform.Find("Border/Card/Reload").gameObject;
            var reloadFill = reloadRoot.transform.Find("Fill").GetComponent<Image>();
            var cardButton = view.transform.Find("Border/Card").GetComponent<Button>();
            var swapButton = view.transform.Find("Border/Card/Swap").GetComponent<Button>();
            var reloadCount = 0;
            var swapCount = 0;
            view.ReloadPressed += () => reloadCount++;
            view.SwapPressed += () => swapCount++;

            view.SetCategory("Heavy");
            Assert.IsTrue(category.gameObject.activeSelf);
            Assert.AreEqual("HEAVY", category.text);
            view.SetCategory(string.Empty);
            Assert.IsFalse(category.gameObject.activeSelf);
            view.SetReloadProgress(0.6f);
            Assert.IsTrue(reloadRoot.activeSelf);
            Assert.AreEqual(0.6f, reloadFill.rectTransform.anchorMax.x, 0.001f);
            view.SetReloadProgress(0f);
            Assert.IsFalse(reloadRoot.activeSelf);
            cardButton.onClick.Invoke();
            swapButton.onClick.Invoke();
            Assert.AreEqual(1, reloadCount);
            Assert.AreEqual(1, swapCount);
        }

        [Test]
        public void StoryHudViewMeleeButtonTriggersEventAndUpdatesRing()
        {
            var instance = Object.Instantiate(Load(StoryUiPrefabPath));
            _created.Add(instance);
            var hud = instance.GetComponentInChildren<StoryHudView>(true);
            typeof(StoryHudView).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(hud, null);
            var melee = hud.transform.Find("MeleeButton").GetComponent<Button>();
            var ring = melee.transform.Find("Ring").GetComponent<Image>();
            var pressedCount = 0;
            hud.MeleePressed += () => pressedCount++;

            hud.SetMeleeFill(0.35f);
            Assert.AreEqual(0.35f, ring.fillAmount, 0.001f);
            melee.onClick.Invoke();
            Assert.AreEqual(1, pressedCount);
        }

        private static GameObject Load(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);

        private static void AssertBottomRightClear(Rect safeArea, RectTransform[] targets)
        {
            var rects = new Rect[targets.Length];
            for (var index = 0; index < targets.Length; index++)
            {
                rects[index] = RectInRoot(targets[index], safeArea);
            }

            AssertAllDisjoint(rects, safeArea);
        }

        private static void AssertTopRightClear(
            Rect safeArea,
            RectTransform pause,
            RectTransform counters,
            RadarHudView radar
        )
        {
            var pauseRect = RectInRoot(pause, safeArea);
            var countersRect = RectInRoot(counters, safeArea);
            var radarBounds = RectInRoot((RectTransform)radar.transform, safeArea);
            var distance = RectInRoot((RectTransform)radar.transform.Find("Distance"), radarBounds);
            AssertAllDisjoint(new[] { pauseRect, countersRect, radarBounds }, safeArea);
            AssertAllDisjoint(new[] { pauseRect, countersRect, distance }, safeArea);
        }

        private static void AssertAllDisjoint(Rect[] rects, Rect bounds)
        {
            for (var first = 0; first < rects.Length; first++)
            {
                var rect = rects[first];
                Assert.IsTrue(rect.xMin >= bounds.xMin - 0.1f && rect.xMax <= bounds.xMax + 0.1f);
                Assert.IsTrue(rect.yMin >= bounds.yMin - 0.1f && rect.yMax <= bounds.yMax + 0.1f);
                for (var second = first + 1; second < rects.Length; second++)
                {
                    Assert.IsFalse(rect.Overlaps(rects[second]), $"{first} overlaps {second}");
                }
            }
        }

        private static Rect RectInRoot(RectTransform rect, Rect rootRect)
        {
            var anchorX = Mathf.Lerp(rootRect.xMin, rootRect.xMax, rect.anchorMin.x);
            var anchorY = Mathf.Lerp(rootRect.yMin, rootRect.yMax, rect.anchorMin.y);
            var size = rect.sizeDelta;
            var min = new Vector2(anchorX, anchorY) + rect.anchoredPosition - Vector2.Scale(rect.pivot, size);
            return new Rect(min, size);
        }

        private RectTransform CreateRoot()
        {
            var holder = new GameObject("TestHudRoot", typeof(RectTransform));
            _created.Add(holder);
            return (RectTransform)holder.transform;
        }
    }
}
