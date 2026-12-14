using System.Collections.Generic;
using ALS.Core;
using ALS.Game;
using ALS.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class WaveWeaponFlowTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown() => _created.ForEach(Object.DestroyImmediate);

        [Test]
        public void WaveWeaponPoolRespectsTierUnlocksAcrossWaves()
        {
            var catalog = CreateCatalog(
                "rifle",
                "shotgun",
                "flamer",
                "cryo",
                "railgun",
                "minigun",
                "arcgun",
                "sawlauncher",
                "launcher",
                "minelayer",
                "drone",
                "blackhole"
            );
            var pool = new WaveWeaponPool(catalog, new SequenceRandom(0.1f, 0.4f, 0.65f, 0.85f, 0.96f));

            var early = SamplePicks(pool, 1, string.Empty, 12);
            CollectionAssert.IsSubsetOf(early, new[] { "rifle", "shotgun", "flamer", "cryo" });
            Assert.IsFalse(early.Contains("railgun"));
            Assert.IsFalse(early.Contains("launcher"));

            var mid = SamplePicks(pool, 4, string.Empty, 24);
            Assert.IsTrue(mid.Contains("railgun") || mid.Contains("minigun"));
            Assert.IsFalse(mid.Contains("launcher"));
            Assert.IsFalse(mid.Contains("blackhole"));

            var late = SamplePicks(pool, 7, string.Empty, 36);
            Assert.IsTrue(late.Contains("launcher") || late.Contains("blackhole") || late.Contains("drone"));
        }

        [Test]
        public void WaveWeaponPoolAvoidsCurrentHeavyWhenAlternativesExist()
        {
            var catalog = CreateCatalog("rifle", "shotgun");
            var random = new SequenceRandom(0f, 0.5f, 0.99f);
            var pool = new WaveWeaponPool(catalog, random);

            for (var step = 0; step < 6; step++)
            {
                Assert.AreEqual("shotgun", pool.Pick(1, "rifle").WeaponId);
            }

            var singlePool = new WaveWeaponPool(CreateCatalog("rifle"), random);
            Assert.AreEqual("rifle", singlePool.Pick(1, "rifle").WeaponId);
        }

        [Test]
        public void WaveWeaponSwapUpdatesLoadoutAndRefillsCleanly()
        {
            var rifle = CreateWeapon("rifle", "Assault Rifle", 30, 150);
            var shotgun = CreateWeapon("shotgun", "Shotgun", 6, 36);
            var loadout = new WeaponLoadout(new StoryInventory());
            loadout.SetPistolCapacity(8, 64);

            WaveWeaponChoice.EquipWeapon(loadout, rifle);
            AssertEquipped(loadout, "rifle", 30, 150);

            loadout.TryConsume(12);
            Assert.AreEqual(18, loadout.Magazine);

            WaveWeaponChoice.EquipWeapon(loadout, shotgun);
            AssertEquipped(loadout, "shotgun", 6, 36);

            loadout.TryConsume(3);
            loadout.Toggle();
            Assert.IsFalse(loadout.IsHeavyActive);
            WaveWeaponChoice.EquipWeapon(loadout, shotgun);
            AssertEquipped(loadout, "shotgun", 6, 36);
        }

        [Test]
        public void WaveWeaponChoiceOffersSwapEveryThirdLevel()
        {
            var catalog = CreateCatalog("rifle", "shotgun");
            var loadout = new WeaponLoadout(new StoryInventory());
            var pool = new WaveWeaponPool(catalog, new SequenceRandom(0f));
            var choice = new WaveWeaponChoice(pool, loadout, () => 2, null);

            Assert.IsFalse(choice.TryBuildOffer(1, out _, out _));
            Assert.IsFalse(choice.TryBuildOffer(2, out _, out _));
            Assert.IsTrue(choice.TryBuildOffer(3, out var card, out var offered));
            Assert.IsNotNull(offered);
            Assert.IsTrue(card.Title.StartsWith("EQUIP "));
            choice.ApplyOffer(offered);
            Assert.AreEqual(offered.WeaponId, loadout.HeavyId);
        }

        [Test]
        public void PodSchedulePositionAndRadarPrioritizePodOverBoss()
        {
            Assert.IsFalse(WavePodRules.ShouldSpawnPod(0, 2));
            Assert.IsTrue(WavePodRules.ShouldSpawnPod(1, 2));
            Assert.IsFalse(WavePodRules.ShouldSpawnPod(2, 2));
            Assert.IsTrue(WavePodRules.ShouldSpawnPod(3, 2));

            var random = new SequenceRandom(0.1f, 0.5f, 0.25f, 0.5f);
            var landing = WavePodRules.PickPodPosition(Vector3.zero, new Vector2(6f, 11f), pos => pos.x < 0f, random);
            Assert.Less(landing.x, 0f);
            Assert.That(landing.magnitude, Is.InRange(5.9f, 11.1f));

            var podPos = new Vector3(4f, 0f, 5f);
            var bossPos = new Vector3(-9f, 0f, -2f);
            Assert.IsTrue(WaveRadar.TryPickTarget(podPos, bossPos, out var target));
            Assert.AreEqual(podPos, target);
            Assert.IsTrue(WaveRadar.TryPickTarget(null, bossPos, out target));
            Assert.AreEqual(bossPos, target);
            Assert.IsFalse(WaveRadar.TryPickTarget(null, null, out _));
        }

        private static void AssertEquipped(WeaponLoadout loadout, string expectedId, int mag, int reserve)
        {
            Assert.AreEqual(expectedId, loadout.HeavyId);
            Assert.IsTrue(loadout.IsHeavyActive);
            Assert.AreEqual(mag, loadout.MagazineSize);
            Assert.AreEqual(reserve, loadout.MaxReserve);
            Assert.AreEqual(mag, loadout.Magazine);
            Assert.AreEqual(reserve, loadout.Reserve);
        }

        private static HashSet<string> SamplePicks(WaveWeaponPool pool, int wave, string excludeId, int count)
        {
            var seen = new HashSet<string>();
            for (var index = 0; index < count; index++)
            {
                var picked = pool.Pick(wave, excludeId);
                if (picked != null)
                {
                    seen.Add(picked.WeaponId);
                }
            }

            return seen;
        }

        private WeaponCatalog CreateCatalog(params string[] ids)
        {
            var catalog = ScriptableObject.CreateInstance<WeaponCatalog>();
            _created.Add(catalog);
            var serialized = new SerializedObject(catalog);
            var list = serialized.FindProperty("_heavies");
            list.arraySize = ids.Length;
            for (var index = 0; index < ids.Length; index++)
            {
                list.GetArrayElementAtIndex(index).objectReferenceValue = CreateWeapon(ids[index], ids[index], 10, 40);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        private HeavyWeaponData CreateWeapon(string id, string title, int magSize, int maxReserve)
        {
            var weapon = ScriptableObject.CreateInstance<HeavyWeaponData>();
            _created.Add(weapon);
            var serialized = new SerializedObject(weapon);
            serialized.FindProperty("_id").stringValue = id;
            serialized.FindProperty("_title").stringValue = title;
            serialized.FindProperty("_magazineSize").intValue = magSize;
            serialized.FindProperty("_maxReserve").intValue = maxReserve;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return weapon;
        }

        private sealed class SequenceRandom : IRandomSource
        {
            private readonly float[] _values;
            private int _index;

            public SequenceRandom(params float[] values) => _values = values.Length > 0 ? values : new[] { 0.5f };

            public float NextValue()
            {
                var value = _values[_index % _values.Length];
                _index++;
                return value;
            }
        }
    }
}
