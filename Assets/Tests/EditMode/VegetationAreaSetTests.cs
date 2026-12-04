using ALS.Atmosphere;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class VegetationAreaSetTests
    {
        [Test]
        public void AddingTheSameAssetTwiceKeepsOneArea()
        {
            var set = new VegetationAreaSet();
            var asset = new TextAsset(VegetationDataTests.BuildBytes());
            Assert.IsTrue(set.Add(asset));
            Assert.IsFalse(set.Add(asset));
            Assert.AreEqual(1, set.Count);
            Assert.AreEqual(2, set.LargestCellCount);
        }

        [Test]
        public void RemoveDropsOnlyKnownAssets()
        {
            var set = new VegetationAreaSet();
            var asset = new TextAsset(VegetationDataTests.BuildBytes());
            Assert.IsFalse(set.Remove(asset));
            set.Add(asset);
            Assert.IsTrue(set.Remove(asset));
            Assert.AreEqual(0, set.Count);
        }

        [Test]
        public void NullAssetsAreIgnored()
        {
            Assert.IsFalse(new VegetationAreaSet().Add(null));
        }
    }
}
