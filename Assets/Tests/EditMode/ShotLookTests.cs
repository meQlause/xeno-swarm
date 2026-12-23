using System.Collections.Generic;
using ALS.Core;
using ALS.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class ShotLookTests
    {
        private const string CatalogPath = "Assets/Data/Weapons/WeaponCatalog.asset";

        [Test]
        public void EveryHeavyWeaponHasALook()
        {
            foreach (var weapon in LoadCatalog().Heavies)
            {
                Assert.IsNotNull(weapon.Look, weapon.WeaponId);
            }
        }

        [Test]
        public void ConeWeaponsStreamAndArcWeaponsDrawLightning()
        {
            foreach (var weapon in LoadCatalog().Heavies)
            {
                if (weapon.Style == FireStyle.Cone)
                {
                    Assert.IsNotNull(weapon.Look.Stream, weapon.WeaponId);
                }

                if (weapon.Style == FireStyle.Arc)
                {
                    Assert.IsNotNull(weapon.Look.Arc, weapon.WeaponId);
                }
            }
        }

        [Test]
        public void ElementalWeaponsDoNotShareTheirImpact()
        {
            var catalog = LoadCatalog();
            var impacts = new HashSet<ParticleSystem>();
            foreach (var weaponId in new[] { "rifle", "flamer", "cryo", "arcgun", "drone" })
            {
                Assert.IsTrue(impacts.Add(catalog.Find(weaponId).Look.Impact), weaponId);
            }
        }

        [Test]
        public void MissingLookFallsBackToTheMountEffects()
        {
            var host = new GameObject("Fallback");
            var fallback = host.AddComponent<ParticleSystem>();
            var effects = new HeavyEffects(fallback, fallback, fallback);
            var look = ScriptableObject.CreateInstance<ShotLook>();
            Assert.AreSame(fallback, effects.MuzzleFor(null));
            Assert.AreSame(fallback, effects.ImpactFor(look));
            Assert.AreSame(fallback, effects.IgnitedFor(look));
            Assert.AreSame(fallback, effects.BlastFor(null));
            Object.DestroyImmediate(look);
            Object.DestroyImmediate(host);
        }

        [Test]
        public void ShotNoticeKeepsTheRequestAndWeapon()
        {
            var notice = new ShotNotice(new ShotRequest(1, Vector3.one, 90f), 4);
            Assert.AreEqual(4, notice.WeaponIndex);
            Assert.AreEqual(1, notice.Request.WeaponSlot);
            Assert.AreEqual(90f, notice.Request.YawDegrees);
        }

        private static WeaponCatalog LoadCatalog() => AssetDatabase.LoadAssetAtPath<WeaponCatalog>(CatalogPath);
    }
}
