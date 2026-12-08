using ALS.Combat;
using ALS.Core;
using ALS.Feedback;
using ALS.Game;
using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class ExplosionAndSignatureTests
    {
        [Test]
        public void ExplosionRulesScaleShakeByRadiusAndClamp()
        {
            var small = ExplosionRules.ShakeForRadius(1f, 0.4f);
            var medium = ExplosionRules.ShakeForRadius(3.5f, 0.4f);
            var huge = ExplosionRules.ShakeForRadius(50f, 0.4f);
            Assert.AreEqual(0f, ExplosionRules.ShakeForRadius(0f, 0.4f));
            Assert.Less(small, medium);
            Assert.Less(medium, huge);
            Assert.AreEqual(1.0f, huge, 0.001f);
        }

        [Test]
        public void ExplosionRulesMapColorsDecalsAndDeathDurationsPerElement()
        {
            Assert.AreNotEqual(ExplosionRules.ColorFor(DamageKind.Fire), ExplosionRules.ColorFor(DamageKind.Cryo));
            Assert.AreNotEqual(ExplosionRules.ColorFor(DamageKind.Shock), ExplosionRules.ColorFor(DamageKind.Acid));
            Assert.IsTrue(ExplosionRules.HasFrostDecal(DamageKind.Cryo));
            Assert.IsFalse(ExplosionRules.HasFrostDecal(DamageKind.Fire));
            Assert.IsTrue(ExplosionRules.HasScorchDecal(DamageKind.Fire));
            Assert.IsTrue(ExplosionRules.HasScorchDecal(DamageKind.Plasma));
            Assert.IsTrue(ExplosionRules.HasScorchDecal(DamageKind.Shock));
            Assert.IsTrue(ExplosionRules.HasAcidPuddle(DamageKind.Acid));

            Assert.AreEqual(1.2f, ExplosionRules.DeathDuration(DamageKind.Fire), 0.001f);
            Assert.AreEqual(0.9f, ExplosionRules.DeathDuration(DamageKind.Cryo), 0.001f);
            Assert.AreEqual(0.6f, ExplosionRules.DeathDuration(DamageKind.Shock), 0.001f);
            Assert.AreEqual(4.0f, ExplosionRules.DeathDuration(DamageKind.Acid), 0.001f);
            Assert.AreEqual(1.0f, ExplosionRules.DeathDuration(DamageKind.Plasma), 0.001f);
        }

        [Test]
        public void SignatureRulesCoverAllSixSignatureMods()
        {
            Assert.AreEqual(2.2f, SignatureRules.DamageMultiplier(SignatureMod.ChargedShot, true), 0.001f);
            Assert.AreEqual(1f, SignatureRules.DamageMultiplier(SignatureMod.ChargedShot, false), 0.001f);
            Assert.AreEqual(2, SignatureRules.BonusPierce(SignatureMod.ChargedShot));
            Assert.AreEqual(2, SignatureRules.BonusPierce(SignatureMod.PiercingRounds));
            Assert.AreEqual(DamageKind.Fire, SignatureRules.HitKind(SignatureMod.IncendiaryPellets));
            Assert.AreEqual(DamageKind.Shock, SignatureRules.HitKind(SignatureMod.ChainArc));
            Assert.AreEqual(DamageKind.Fire, SignatureRules.HitKind(SignatureMod.LingeringFire));
            Assert.AreEqual(12f, SignatureRules.ChainArcRangeFor(true), 0.001f);
            Assert.AreEqual(2, SignatureRules.ChainArcCountFor(true));
            Assert.AreEqual(3f, SignatureRules.LingeringDurationFor(true), 0.001f);

            var center = new Vector3(4f, 0f, -2f);
            var clusters = SignatureRules.ClusterOffsets(center, 4f);
            Assert.AreEqual(3, clusters.Length);
            Assert.AreNotEqual(clusters[0], clusters[1]);
            Assert.AreNotEqual(clusters[1], clusters[2]);
            Assert.AreEqual(4f * 0.55f, Vector3.Distance(center, clusters[0]), 0.01f);
        }

        [Test]
        public void StoryStatsUnlocksPistolSignatureWhenAllPistolTracksAreMaxed()
        {
            var defs = StoryDataAssets.LoadDefinitions();
            var inventory = new StoryInventory { Scrap = 10000 };
            var ledgers = new StoryLedgers(defs, inventory);
            var stats = new StatModifiers();
            var story = new StoryStats(defs, ledgers, stats, new Health(100));
            ledgers.Upgrades.Changed += story.Apply;

            foreach (var track in defs.Tracks)
            {
                if (track.WeaponId != WeaponIds.Pistol)
                {
                    continue;
                }

                for (var tier = 0; tier < track.TierCount; tier++)
                {
                    Assert.IsTrue(ledgers.Upgrades.TryBuy(track.TrackId));
                }
            }

            Assert.IsTrue(stats.HasSignature((int)SignatureMod.ChargedShot));
        }
    }
}
