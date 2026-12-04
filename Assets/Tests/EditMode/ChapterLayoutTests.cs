using ALS.Streaming;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class ChapterLayoutTests
    {
        private ChapterLayout _layout;

        [SetUp]
        public void CreateLayout()
        {
            _layout = ScriptableObject.CreateInstance<ChapterLayout>();
            var first = new StreamingArea("A1", "Ch_A1", new Rect(0f, 0f, 100f, 100f));
            first.Assign(null, new[] { "cp0" });
            var second = new StreamingArea("A2", "Ch_A2", new Rect(150f, 0f, 100f, 100f));
            second.Assign(null, new[] { "cp1", "cp2" });
            _layout.SetAreas(new[] { first, second });
        }

        [TearDown]
        public void DestroyLayout()
        {
            Object.DestroyImmediate(_layout);
        }

        [Test]
        public void AreaAtReturnsTheContainingArea()
        {
            Assert.AreEqual(0, _layout.AreaAt(new Vector3(50f, 5f, 50f), 1));
            Assert.AreEqual(1, _layout.AreaAt(new Vector3(200f, 5f, 50f), 0));
        }

        [Test]
        public void AreaAtPicksTheNearestWhenInAGap()
        {
            Assert.AreEqual(0, _layout.AreaAt(new Vector3(110f, 0f, 50f), 0));
            Assert.AreEqual(1, _layout.AreaAt(new Vector3(140f, 0f, 50f), 0));
        }

        [Test]
        public void AreaAtKeepsTheCurrentAreaOnATie()
        {
            Assert.AreEqual(1, _layout.AreaAt(new Vector3(125f, 0f, 50f), 1));
            Assert.AreEqual(0, _layout.AreaAt(new Vector3(125f, 0f, 50f), 0));
        }

        [Test]
        public void CheckpointsMapToTheirArea()
        {
            Assert.AreEqual(0, _layout.AreaOfCheckpoint("cp0"));
            Assert.AreEqual(1, _layout.AreaOfCheckpoint("cp2"));
            Assert.AreEqual(-1, _layout.AreaOfCheckpoint("missing"));
            Assert.AreEqual(-1, _layout.AreaOfCheckpoint(null));
        }

        [Test]
        public void DefaultsKeepOneAheadAndOneBehind()
        {
            Assert.AreEqual(1, _layout.Ahead);
            Assert.AreEqual(1, _layout.Behind);
            Assert.AreEqual(2, _layout.Count);
        }
    }
}
