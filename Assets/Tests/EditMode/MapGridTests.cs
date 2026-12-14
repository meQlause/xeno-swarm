using ALS.Core;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class MapGridTests
    {
        [Test]
        public void KeepsOpenCellsThroughJson()
        {
            var made = MapGrid.Pack(new Vector2(10f, 20f), 2f, 3, new[] { true, false, false, false, true, false });
            var grid = MapGrid.FromJson(JsonUtility.ToJson(made));
            Assert.IsTrue(grid.Contains(new Vector2(11f, 21f)));
            Assert.IsTrue(grid.Contains(new Vector2(13f, 23f)));
            Assert.IsFalse(grid.Contains(new Vector2(13f, 21f)));
            Assert.AreEqual(Rect.MinMaxRect(10f, 20f, 14f, 24f), grid.Bounds());
        }

        [Test]
        public void FloodStopsAtWalls()
        {
            var isOpen = new[] { true, false, true, true, false, true };
            var reached = MapFlood.Reachable(isOpen, 3, new[] { 0 });
            Assert.AreEqual(new[] { true, false, false, true, false, false }, reached);
        }

        [Test]
        public void EveryChapterHasAScannedMap()
        {
            for (var chapter = 1; chapter <= 8; chapter++)
            {
                var asset = Resources.Load<TextAsset>("Story/map" + chapter);
                Assert.IsNotNull(asset, "map" + chapter);
                Assert.Greater(MapGrid.FromJson(asset.text).Bounds().width, 100f, "map" + chapter);
            }
        }
    }
}
