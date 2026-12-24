using System.Collections.Generic;
using ALS.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Tests.EditMode
{
    public class WeaponSwapViewTests
    {
        private const float Tolerance = 0.001f;
        private readonly List<GameObject> _created = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            _created.ForEach(Object.DestroyImmediate);
            _created.Clear();
        }

        [Test]
        public void StyleHoldsEveryMaterialAndFont()
        {
            var style = WeaponHudStyle.Load();
            Assert.IsNotNull(style.Glass);
            Assert.IsNotNull(style.Gauge);
            Assert.IsNotNull(style.Picture);
            Assert.IsNotNull(style.Shadow);
            var root = CreateRoot();
            Assert.IsNotNull(style.AddTitle("Title", root, 20f, default).font);
            Assert.IsNotNull(style.AddBody("Body", root, 20f, default).font);
        }

        [TestCase(WeaponChangeKind.Swapped, "NOW USING")]
        [TestCase(WeaponChangeKind.ReloadStopped, "RELOAD STOPPED")]
        [TestCase(WeaponChangeKind.NewWeapon, "NEW WEAPON")]
        [TestCase(WeaponChangeKind.OutOfAmmo, "OUT OF AMMO")]
        public void CalloutNamesTheWeaponAndTheReason(WeaponChangeKind kind, string reason)
        {
            var view = CreateCallout();
            view.SetWeapon(kind, "Flamer");
            Assert.AreEqual(reason, Text(view.transform, "Place/Words/Reason"));
            Assert.AreEqual("FLAMER", Text(view.transform, "Place/Words/Title"));
        }

        [Test]
        public void CalloutCountsUpToTheMagazine()
        {
            var view = CreateCallout();
            var motion = new WeaponSwapMotion();
            view.SetMagazine(72);
            view.Render(motion);
            Assert.IsFalse(view.gameObject.activeSelf);
            motion.Show(WeaponChangeKind.Swapped);
            view.Render(motion);
            Assert.IsTrue(view.gameObject.activeSelf);
            Assert.AreEqual("0", Text(view.transform, "Place/Words/Count"));
            motion.Step(0.6f, 0.6f);
            view.Render(motion);
            Assert.AreEqual("72", Text(view.transform, "Place/Words/Count"));
        }

        [Test]
        public void SwapButtonCountsRoundsAndLocksWhenEmpty()
        {
            var view = WeaponSwapView.Create(CreateRoot(), null);
            var pressed = 0;
            view.Pressed += () => pressed++;
            view.SetRounds(140);
            var button = view.GetComponent<Button>();
            Assert.AreEqual("140", Text(view.transform, "Face/Rounds"));
            Assert.IsTrue(button.interactable);
            button.onClick.Invoke();
            Assert.AreEqual(1, pressed);
            view.SetRounds(0);
            Assert.AreEqual("EMPTY", Text(view.transform, "Face/Rounds"));
            Assert.IsFalse(button.interactable);
        }

        [Test]
        public void CardShowsRoundsThenTheReload()
        {
            var view = StoryWeaponHudView.Create(CreateRoot());
            var gauge = view.transform.Find("Face/Gauge").GetComponent<HudShape>();
            var reloads = 0;
            view.ReloadPressed += () => reloads++;
            view.SetWeapon("Flamer");
            view.SetAmmo(50, 300, 100);
            view.ShowRounds();
            Assert.AreEqual("FLAMER", Text(view.transform, "Face/Title"));
            Assert.AreEqual(0.5f, gauge.Look.x, Tolerance);
            view.ShowBusy(0.25f);
            Assert.AreEqual(0.25f, gauge.Look.x, Tolerance);
            view.SetAmmo(0, 0, 100);
            Assert.AreEqual("EMPTY", Text(view.transform, "Face/Ammo"));
            view.GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(1, reloads);
        }

        private static string Text(Transform root, string path) => root.Find(path).GetComponent<TMP_Text>().text;

        private WeaponCalloutView CreateCallout()
        {
            var eye = new GameObject("Eye", typeof(Camera));
            var player = new GameObject("Player");
            _created.Add(eye);
            _created.Add(player);
            return WeaponCalloutView.Create(CreateRoot(), eye.GetComponent<Camera>(), player.transform);
        }

        private Transform CreateRoot()
        {
            var holder = new GameObject("Hud", typeof(RectTransform), typeof(Canvas));
            _created.Add(holder);
            return holder.transform;
        }
    }
}
