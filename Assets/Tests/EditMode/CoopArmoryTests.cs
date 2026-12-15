using System.Collections.Generic;
using ALS.Core;
using ALS.Game;
using ALS.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class CoopArmoryTests
    {
        private const int MagazineSize = 4;
        private const int MaxReserve = 12;
        private const float ReloadSeconds = 1.5f;

        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown() => _created.ForEach(Object.DestroyImmediate);

        [Test]
        public void LedgerSpendsMagazineAndStartsReloadOnLastRound()
        {
            var ledger = CreateLedger(out var loadout);
            for (var shot = 0; shot < MagazineSize; shot++)
            {
                Assert.IsTrue(ledger.TrySpend(1, ReloadSeconds));
            }

            Assert.AreEqual(0, loadout.Magazine);
            Assert.IsTrue(ledger.IsReloading);
            Assert.IsFalse(ledger.TrySpend(1, ReloadSeconds));
        }

        [Test]
        public void LedgerReloadCompletesAfterReloadSeconds()
        {
            var ledger = CreateLedger(out var loadout);
            for (var shot = 0; shot < MagazineSize; shot++)
            {
                ledger.TrySpend(1, ReloadSeconds);
            }

            ledger.Tick(ReloadSeconds - 0.1f);
            Assert.IsTrue(ledger.IsReloading);
            ledger.Tick(0.2f);
            Assert.IsFalse(ledger.IsReloading);
            Assert.AreEqual(MagazineSize, loadout.Magazine);
            Assert.IsTrue(ledger.TrySpend(1, ReloadSeconds));
        }

        [Test]
        public void LedgerWithoutReserveNeverReloads()
        {
            var inventory = new StoryInventory();
            var loadout = new WeaponLoadout(inventory);
            loadout.SetCapacity(MagazineSize, MaxReserve);
            loadout.Equip(new HeavyStack("rifle", 1, 0));
            var ledger = new HeavyAmmoLedger(loadout);
            Assert.IsTrue(ledger.TrySpend(1, ReloadSeconds));
            Assert.IsFalse(ledger.IsReloading);
            Assert.IsFalse(ledger.TrySpend(1, ReloadSeconds));
            ledger.CancelReload();
            Assert.IsFalse(ledger.IsReloading);
        }

        [Test]
        public void LoadoutClearDropsHeavyAndReturnsToPistol()
        {
            CreateLedger(out var loadout);
            loadout.Clear();
            Assert.IsFalse(loadout.HasHeavy);
            Assert.AreEqual(0, loadout.Magazine);
            Assert.AreEqual(0, loadout.Reserve);
            Assert.IsFalse(loadout.IsHeavyActive);
        }

        [Test]
        public void ShotsPerSecondScalesFireRateAndChargeWithBonus()
        {
            var rapid = CreateWeapon("rifle", 5f, 0f);
            var charged = CreateWeapon("railgun", 5f, 2f);
            Assert.AreEqual(7.5f, rapid.ShotsPerSecond(0.5f), 0.0001f);
            Assert.AreEqual(0.75f, charged.ShotsPerSecond(0.5f), 0.0001f);
        }

        [Test]
        public void CatalogIndexOfFindsWeaponOrMinusOne()
        {
            var catalog = CreateCatalog(CreateWeapon("rifle", 5f, 0f), CreateWeapon("cryo", 5f, 0f));
            Assert.AreEqual(1, catalog.IndexOf("cryo"));
            Assert.AreEqual(-1, catalog.IndexOf("missing"));
        }

        [Test]
        public void TeamWeaponCardsOffersOnlyOnWeaponLevelsAndRequeues()
        {
            var catalog = CreateCatalog(CreateWeapon("rifle", 5f, 0f), CreateWeapon("shotgun", 5f, 0f));
            var cards = new TeamWeaponCards(new WaveWeaponPool(catalog, new FixedRandom()), catalog, () => 1);
            cards.Enqueue(2);
            cards.Enqueue(3);
            Assert.IsFalse(cards.Open().IsOffered);
            var offer = cards.Open();
            Assert.IsTrue(offer.IsOffered);
            Assert.AreEqual(0, offer.CatalogIndex);
            cards.Requeue();
            Assert.IsTrue(cards.Open().IsOffered);
            Assert.IsFalse(cards.Open().IsOffered);
        }

        [Test]
        public void TeamWeaponCardsResetForgetsQueuedLevels()
        {
            var catalog = CreateCatalog(CreateWeapon("rifle", 5f, 0f));
            var cards = new TeamWeaponCards(new WaveWeaponPool(catalog, new FixedRandom()), catalog, () => 1);
            cards.Enqueue(3);
            cards.Reset();
            Assert.IsFalse(cards.Open().IsOffered);
        }

        [Test]
        public void ServerHeavyTracksEquipRefillAndClear()
        {
            var limits = ScriptableObject.CreateInstance<ShotLimits>();
            _created.Add(limits);
            var heavy = new ServerHeavy(null, limits, new StatModifiers());
            heavy.Equip(CreateWeapon("rifle", 5f, 0f));
            Assert.IsTrue(heavy.HasWeapon);
            Assert.IsFalse(heavy.TryRefill());
            heavy.Clear();
            Assert.IsFalse(heavy.HasWeapon);
        }

        [Test]
        public void WeaponCardIsBuiltFromWeaponTitleAndRarity()
        {
            var catalog = CreateCatalog(CreateWeapon("rifle", 5f, 0f));
            var loadout = new WeaponLoadout(new StoryInventory());
            var choice = new WaveWeaponChoice(new WaveWeaponPool(catalog, new FixedRandom()), loadout, () => 1, null);
            var card = choice.BuildCard(catalog.Heavies[0], Rarity.Epic);
            StringAssert.Contains("RIFLE", card.Title);
            Assert.AreEqual(Rarity.Epic, card.Rarity);
        }

        private static HeavyAmmoLedger CreateLedger(out WeaponLoadout loadout)
        {
            loadout = new WeaponLoadout(new StoryInventory());
            loadout.SetCapacity(MagazineSize, MaxReserve);
            loadout.Equip(new HeavyStack("rifle", MagazineSize, MaxReserve));
            return new HeavyAmmoLedger(loadout);
        }

        private WeaponCatalog CreateCatalog(params HeavyWeaponData[] weapons)
        {
            var catalog = ScriptableObject.CreateInstance<WeaponCatalog>();
            _created.Add(catalog);
            var serialized = new SerializedObject(catalog);
            var list = serialized.FindProperty("_heavies");
            list.arraySize = weapons.Length;
            for (var index = 0; index < weapons.Length; index++)
            {
                list.GetArrayElementAtIndex(index).objectReferenceValue = weapons[index];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        private HeavyWeaponData CreateWeapon(string id, float fireRate, float chargeSeconds)
        {
            var weapon = ScriptableObject.CreateInstance<HeavyWeaponData>();
            _created.Add(weapon);
            var serialized = new SerializedObject(weapon);
            serialized.FindProperty("_id").stringValue = id;
            serialized.FindProperty("_title").stringValue = id;
            serialized.FindProperty("_magazineSize").intValue = MagazineSize;
            serialized.FindProperty("_maxReserve").intValue = MaxReserve;
            serialized.FindProperty("_fireRate").floatValue = fireRate;
            serialized.FindProperty("_chargeSeconds").floatValue = chargeSeconds;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return weapon;
        }

        private sealed class FixedRandom : IRandomSource
        {
            public float NextValue() => 0f;
        }
    }
}
