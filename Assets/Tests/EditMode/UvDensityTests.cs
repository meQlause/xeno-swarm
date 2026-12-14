using ALS.Editor.Art;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class UvDensityTests
    {
        private static readonly Vector3[] _quadVertices =
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(2f, 0f, 0f),
            new Vector3(2f, 0f, 2f),
            new Vector3(0f, 0f, 2f),
        };

        private static readonly Vector2[] _unitUvs =
        {
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(1f, 1f),
            new Vector2(0f, 1f),
        };

        private static readonly int[] _quadTriangles = { 0, 2, 1, 0, 3, 2 };

        [Test]
        public void MetersPerUvMeasuresHowManyMetersOneUvUnitSpans()
        {
            var surface = new UvSurface(_quadVertices, _unitUvs, _quadTriangles, Vector3.one);
            Assert.AreEqual(2f, UvDensity.MetersPerUv(surface), 0.0001f);
        }

        [Test]
        public void MetersPerUvIncludesObjectScale()
        {
            var surface = new UvSurface(_quadVertices, _unitUvs, _quadTriangles, new Vector3(3f, 3f, 3f));
            Assert.AreEqual(6f, UvDensity.MetersPerUv(surface), 0.0001f);
        }

        [Test]
        public void MetersPerUvIsZeroWhenUvsAreCollapsed()
        {
            var collapsed = new[] { Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero };
            var surface = new UvSurface(_quadVertices, collapsed, _quadTriangles, Vector3.one);
            Assert.AreEqual(0f, UvDensity.MetersPerUv(surface));
        }

        [Test]
        public void ScaleUvsMultipliesEveryCoordinate()
        {
            var uvs = new[] { new Vector2(0.5f, 0.25f), new Vector2(1f, 0f) };
            UvDensity.ScaleUvs(uvs, 4f);
            Assert.AreEqual(new Vector2(2f, 1f), uvs[0]);
            Assert.AreEqual(new Vector2(4f, 0f), uvs[1]);
        }
    }
}
