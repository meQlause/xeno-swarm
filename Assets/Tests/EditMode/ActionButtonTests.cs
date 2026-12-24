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
    public class ActionButtonTests
    {
        private const string StoryUiPrefabPath = "Assets/UI/Prefabs/Story/StoryUi.prefab";

        private RectTransform _root;

        [SetUp]
        public void CreateRoot()
        {
            var canvas = new GameObject("Root", typeof(RectTransform), typeof(Canvas));
            _root = (RectTransform)canvas.transform;
        }

        [TearDown]
        public void DestroyRoot() => Object.DestroyImmediate(_root.gameObject);

        [Test]
        public void ActionButtonCountsSecondsAndExplainsAnEmptyStock()
        {
            var area = RuntimeUi.Rect("Button", _root);
            area.sizeDelta = new Vector2(100f, 100f);
            var button = ActionButton.Create(area, new ButtonLook(ButtonGlyph.Medkit, Color.green));
            var count = area.Find("Body/Count").GetComponent<TMP_Text>();
            var badge = area.Find("Body/Badge").GetComponent<TMP_Text>();
            var reason = area.Find("Body/Reason").GetComponent<TMP_Text>();
            Assert.IsFalse(count.enabled);
            button.SetCharge(new AbilityCharge(6.41f, 10f, 0));
            Assert.IsTrue(count.enabled);
            Assert.AreEqual("6.5", count.text);
            button.SetCharge(new AbilityCharge(0f, 10f, 0));
            Assert.IsFalse(count.enabled);
            button.SetStock(0, "EMPTY");
            Assert.AreEqual("EMPTY", reason.text);
            Assert.AreEqual("0", badge.text);
            Assert.IsTrue(badge.enabled);
        }

        [Test]
        public void StoryHudViewMeleeButtonTriggersEventAndShowsItsCharge()
        {
            var instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(StoryUiPrefabPath), _root);
            var hud = instance.GetComponentInChildren<StoryHudView>(true);
            typeof(StoryHudView).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(hud, null);
            var melee = hud.transform.Find("MeleeButton").GetComponent<Button>();
            var pressedCount = 0;
            hud.MeleePressed += () => pressedCount++;

            hud.SetMeleeCharge(new AbilityCharge(0.26f, 0.65f, 0));
            Assert.AreEqual(0.6f, melee.transform.Find("Body/Rim").GetComponent<Image>().fillAmount, 0.001f);
            Assert.AreEqual(0.4f, melee.transform.Find("Body/Shade").GetComponent<Image>().fillAmount, 0.001f);
            melee.onClick.Invoke();
            Assert.AreEqual(1, pressedCount);
        }
    }
}
