using System.Collections.Generic;
using ALS.Core;
using ALS.Editor;
using ALS.Game;
using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WeaponCategoryTests
    {
        [TestCase(WeaponCategory.Sidearm, "SIDEARM")]
        [TestCase(WeaponCategory.Automatic, "AUTOMATIC")]
        [TestCase(WeaponCategory.CloseQuarters, "CLOSE QUARTERS")]
        [TestCase(WeaponCategory.Precision, "PRECISION")]
        [TestCase(WeaponCategory.Explosive, "EXPLOSIVE")]
        [TestCase(WeaponCategory.Exotic, "EXOTIC")]
        public void FormatReturnsUppercaseCategoryLabel(WeaponCategory category, string expected)
        {
            Assert.AreEqual(expected, WeaponCategoryLabel.Format(category));
        }

        [Test]
        public void CatalogPistolCategoryIsSidearm()
        {
            var catalog = StoryDataAssets.LoadCatalog();
            Assert.AreEqual(WeaponCategory.Sidearm, catalog.PistolCategory);
        }

        [Test]
        public void HeavySpecsMapAllTwelveWeaponsToExpectedCategories()
        {
            var expected = new Dictionary<string, WeaponCategory>
            {
                { "rifle", WeaponCategory.Automatic },
                { "minigun", WeaponCategory.Automatic },
                { "shotgun", WeaponCategory.CloseQuarters },
                { "flamer", WeaponCategory.CloseQuarters },
                { "cryo", WeaponCategory.CloseQuarters },
                { "railgun", WeaponCategory.Precision },
                { "sawlauncher", WeaponCategory.Precision },
                { "launcher", WeaponCategory.Explosive },
                { "minelayer", WeaponCategory.Explosive },
                { "arcgun", WeaponCategory.Exotic },
                { "drone", WeaponCategory.Exotic },
                { "blackhole", WeaponCategory.Exotic },
            };
            var specs = HeavySpecsExtra.Combined();
            Assert.AreEqual(expected.Count, specs.Length);
            foreach (var spec in specs)
            {
                Assert.AreEqual(expected[spec.WeaponId], spec.Category, spec.WeaponId);
            }
        }

        [Test]
        public void WeaponPagePresenterPopulatesPistolCategoryOnPanel()
        {
            var defs = StoryDataAssets.LoadDefinitions();
            var ledgers = new StoryLedgers(defs, new StoryInventory());
            var presenter = new WeaponPagePresenter(defs, ledgers);
            var page = presenter.Build();
            Assert.AreEqual("SIDEARM", page.Panel.Category);
        }
    }
}
