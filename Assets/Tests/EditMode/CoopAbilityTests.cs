using System.Collections.Generic;
using ALS.Core;
using ALS.Game;
using ALS.Player;
using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class CoopAbilityTests
    {
        private const float Tolerance = 1.25f;
        private readonly List<Object> _created = new List<Object>();
        private StatModifiers _stats;
        private DodgeData _dodgeData;
        private ShotLimits _limits;

        [SetUp]
        public void SetUp()
        {
            _stats = new StatModifiers();
            _dodgeData = Track(ScriptableObject.CreateInstance<DodgeData>());
            _limits = Track(ScriptableObject.CreateInstance<ShotLimits>());
        }

        [TearDown]
        public void TearDown() => _created.ForEach(Object.DestroyImmediate);

        [Test]
        public void FlatForwardIgnoresHeightAndFallsBack()
        {
            var flat = MeleeArc.FlatForward(new Vector3(0f, 5f, 2f), Vector3.right);
            Assert.AreEqual(Vector3.forward, flat);
            Assert.AreEqual(Vector3.right, MeleeArc.FlatForward(Vector3.up, Vector3.right));
            Assert.AreEqual(Vector3.forward, MeleeArc.FlatForward(Vector3.up, Vector3.up));
        }

        [Test]
        public void GhostProbeFindsOnlyTargetsInsideTheArc()
        {
            var targets = new FakeTargets(new Vector3(0f, 0f, 9f), new Vector3(0f, 0f, -1f));
            var probe = new GhostMeleeProbe(targets, 2.4f, 110f);
            Assert.IsFalse(probe.HasTarget(Vector3.zero, Vector3.forward));
            targets.Add(new Vector3(0.5f, 0f, 1.5f));
            Assert.IsTrue(probe.HasTarget(Vector3.zero, Vector3.forward));
            Assert.IsFalse(probe.HasTarget(Vector3.zero, Vector3.left));
        }

        [Test]
        public void MeleeRequestsAreGatedByCooldownWithTolerance()
        {
            var avatar = Track(new GameObject("Avatar"));
            var abilities = CreateAbilities(avatar);
            var request = new ShotRequest(NetShotServer.MeleeSlot, Vector3.zero, 0f);
            Assert.IsTrue(abilities.TryMelee(request, 10f, avatar.transform));
            Assert.IsFalse(abilities.TryMelee(request, 10.2f, avatar.transform));
            var cooldown = avatar.GetComponent<PlayerMelee>().CooldownSeconds;
            Assert.IsTrue(abilities.TryMelee(request, 10f + (cooldown / Tolerance) + 0.01f, avatar.transform));
        }

        [Test]
        public void MeleeFromFarAwayOriginIsRejected()
        {
            var avatar = Track(new GameObject("Avatar"));
            var abilities = CreateAbilities(avatar);
            var far = new ShotRequest(NetShotServer.MeleeSlot, Vector3.right * 50f, 0f);
            Assert.IsFalse(abilities.TryMelee(far, 5f, avatar.transform));
        }

        [Test]
        public void DodgeIsBusyThenCoolsDownThenRepeats()
        {
            var abilities = CreateAbilities(Track(new GameObject("Avatar")));
            Assert.IsTrue(abilities.TryDodge());
            Assert.IsFalse(abilities.TryDodge());
            abilities.Tick(1f);
            Assert.IsFalse(abilities.TryDodge());
            abilities.Tick(5f);
            Assert.IsTrue(abilities.TryDodge());
        }

        [Test]
        public void FlickerRollAllowsAChainedDodgeAndResetClearsIt()
        {
            _stats.Apply(UpgradeEffect.FlickerRoll, 1f);
            var abilities = CreateAbilities(Track(new GameObject("Avatar")));
            Assert.IsTrue(abilities.TryDodge());
            abilities.Tick(0.7f);
            Assert.IsTrue(abilities.TryDodge());
            Assert.IsFalse(abilities.TryDodge());
            abilities.Reset();
            Assert.IsTrue(abilities.TryDodge());
        }

        [Test]
        public void DodgeInvulnerabilityCoversAnticipationAndAirTime()
        {
            var timing = _dodgeData.ToTiming();
            var abilities = CreateAbilities(Track(new GameObject("Avatar")));
            Assert.AreEqual(timing.Anticipation + timing.Airborne, abilities.DodgeInvulnerableSeconds, 0.0001f);
        }

        private ServerAbilities CreateAbilities(GameObject avatar)
        {
            var melee = avatar.AddComponent<PlayerMelee>();
            return new ServerAbilities(melee, _dodgeData, _limits, _stats);
        }

        private TObject Track<TObject>(TObject item)
            where TObject : Object
        {
            _created.Add(item);
            return item;
        }

        private sealed class FakeTargets : ITargetSource
        {
            private readonly List<Vector3> _positions = new List<Vector3>();

            public FakeTargets(params Vector3[] positions) => _positions.AddRange(positions);

            public int Count => _positions.Count;

            public Vector3 PositionAt(int index) => _positions[index];

            public void Add(Vector3 position) => _positions.Add(position);
        }
    }
}
