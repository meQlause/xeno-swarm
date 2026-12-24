using System.Collections.Generic;
using ALS.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Tests.EditMode
{
    public class ReloadDialViewTests
    {
        private const float DialSize = 200f;
        private readonly List<GameObject> _created = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            _created.ForEach(Object.DestroyImmediate);
            _created.Clear();
        }

        [Test]
        public void DialShowsOnlyWhileThereIsAReload()
        {
            var view = CreateView();
            var motion = new ReloadDialMotion();
            view.Render(motion);
            Assert.IsFalse(view.gameObject.activeSelf);
            motion.Run(0.5f, 1.2f);
            motion.Step(1f, 1f);
            view.Render(motion);
            Assert.IsTrue(view.gameObject.activeSelf);
            Assert.AreEqual(1f, view.GetComponent<CanvasGroup>().alpha, 0.001f);
            Assert.AreEqual(0.5f, view.transform.Find("Arc").GetComponent<Image>().fillAmount, 0.001f);
            motion.Hide();
            view.Render(motion);
            Assert.IsFalse(view.gameObject.activeSelf);
        }

        [Test]
        public void CountStaysOnOneLineAndNothingBlocksTouches()
        {
            var view = CreateView();
            var count = view.GetComponentInChildren<TMP_Text>(true);
            Assert.AreEqual(TextWrappingModes.NoWrap, count.textWrappingMode);
            Assert.IsTrue(count.enableAutoSizing);
            foreach (var graphic in view.GetComponentsInChildren<Graphic>(true))
            {
                Assert.IsFalse(graphic.raycastTarget, graphic.name);
            }
        }

        [Test]
        public void ArcRunsClockwiseFromLeftOfTheCountToItsRight()
        {
            var start = ReloadDialSprites.PointOnArc(0f, DialSize);
            var middle = ReloadDialSprites.PointOnArc(0.5f, DialSize);
            var end = ReloadDialSprites.PointOnArc(1f, DialSize);
            Assert.Less(start.x, 0f);
            Assert.Less(start.y, 0f);
            Assert.AreEqual(0f, middle.x, 0.01f);
            Assert.Greater(middle.y, 0f);
            Assert.AreEqual(-start.x, end.x, 0.01f);
            Assert.Greater(ReloadDialSprites.ArcFill(0f), 0f);
            Assert.Less(ReloadDialSprites.ArcFill(1f), 1f);
        }

        private ReloadDialView CreateView()
        {
            var parent = Track(new GameObject("Hud", typeof(RectTransform)));
            var eye = Track(new GameObject("Eye")).AddComponent<Camera>();
            return ReloadDialView.Create(parent.transform, eye, Track(new GameObject("Player")).transform);
        }

        private GameObject Track(GameObject created)
        {
            _created.Add(created);
            return created;
        }
    }
}
