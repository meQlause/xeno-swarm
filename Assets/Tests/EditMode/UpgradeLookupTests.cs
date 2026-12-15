using ALS.Core;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class UpgradeLookupTests
    {
        private static readonly UpgradeDefinition[] _definitions =
        {
            new UpgradeDefinition("alpha", Rarity.Common, 1),
            new UpgradeDefinition("beta", Rarity.Rare, 2),
        };

        [Test]
        public void FindsDefinitionByIdentifier()
        {
            Assert.AreEqual(1, UpgradeLookup.IndexOf(_definitions, "beta"));
        }

        [Test]
        public void MissingIdentifierIsNotFound()
        {
            Assert.AreEqual(UpgradeLookup.NotFound, UpgradeLookup.IndexOf(_definitions, "gamma"));
        }
    }
}
