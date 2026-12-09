using System.Collections.Generic;
using System.Reflection;
using ALS.Combat;
using ALS.Core;
using ALS.Feedback;
using ALS.Player;
using ALS.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class ReloadAndMeleeTests
    {
        private const int EnemyLayer = 8;
        private const float Step = 1f / 120f;
        private readonly List<Object> _created = new List<Object>();
        private PlayerFeelData _feel;

        [SetUp]
        public void SetUp()
        {
            _feel = ScriptableObject.CreateInstance<PlayerFeelData>();
            _created.Add(_feel);
        }

        [TearDown]
        public void TearDown() => _created.ForEach(Object.DestroyImmediate);

        [Test]
        public void ReloadPoseTiltsKicksRackAndCancelsCleanly()
        {
            var pose = new ReloadPose(_feel);
            pose.Begin(0.5f);
            Assert.IsTrue(pose.IsReloading);
            StepPose(pose, 40);
            Assert.Greater(pose.ArmEuler.x, 10f);
            Assert.Less(pose.ArmEuler.z, -10f);
            StepPose(pose, 30);
            Assert.IsFalse(pose.IsReloading);
            Assert.Less(StepPose(pose, 80), -1f);
            StepPose(pose, 360);
            Assert.AreEqual(0f, pose.ArmEuler.x, 0.1f);
            pose.Begin(1f);
            pose.Cancel();
            Assert.IsFalse(pose.IsReloading);
        }

        [Test]
        public void MeleePoseAndPlayerVisualsRespondToEvents()
        {
            var pose = new MeleePose();
            pose.Play();
            Assert.IsTrue(pose.IsPlaying);
            pose.Step(0.03f);
            Assert.Less(pose.ArmEuler.y, -10f);
            pose.Step(0.10f);
            Assert.Greater(pose.SpineEuler.y, 10f);
            pose.Step(0.15f);
            Assert.IsFalse(pose.IsPlaying);
            Assert.AreEqual(Vector3.zero, pose.ArmEuler);
            var visuals = CreateVisuals();
            visuals.BeginReload(0.6f);
            visuals.CancelReload();
            visuals.PlayMelee();
        }

        [Test]
        public void PlayerMeleeAppliesDamageKnockbackCooldownAndFallback()
        {
            var melee = TrackObject("Melee").AddComponent<PlayerMelee>();
            melee.SetEnemyMask(1 << EnemyLayer);
            var enemy = CreateEnemy(new Vector3(0f, 0f, 2f));
            var struck = 0;
            melee.Struck += () => struck++;
            Assert.IsTrue(PlayerMelee.IsWithinArc(new Vector3(0.5f, 0f, 1.5f), Vector3.forward, 2.4f, 110f));
            Assert.IsFalse(PlayerMelee.IsWithinArc(new Vector3(0f, 0f, -1f), Vector3.forward, 2.4f, 110f));
            Assert.IsFalse(PlayerMelee.IsWithinArc(new Vector3(0f, 0f, 3f), Vector3.forward, 2.4f, 110f));
            Assert.IsTrue(melee.TryStrike(Vector3.zero, Vector3.forward));
            Assert.AreEqual(1, struck);
            Assert.AreEqual(melee.Damage, 100 - enemy.GetComponent<HealthComponent>().Health.Current);
            Assert.AreEqual(melee.Knockback, enemy.GetComponent<FakeActor>().LastImpulse.Push.magnitude, 0.01f);
            Assert.AreEqual(1f, melee.CooldownFill, 0.01f);
            Assert.IsFalse(melee.TryStrike(Vector3.zero, Vector3.forward));
            melee.Tick(0.65f);
            Assert.IsTrue(melee.IsReady);
            var mount = CreateMount(out var loadout);
            loadout.TryConsumePistol(loadout.Pistol.Magazine);
            mount.RequestReload();
            var aim = TrackObject("Aim").AddComponent<FakeActor>();
            aim.Body = melee.transform;
            Assert.IsTrue(melee.TryFallbackStrike(aim, mount));
        }

        [Test]
        public void WeaponMountManualReloadAndSlashVfxWork()
        {
            var mount = CreateMount(out var loadout);
            var startedDuration = 0f;
            var completed = 0;
            mount.ReloadStartedWithDuration += duration => startedDuration = duration;
            mount.ReloadCompleted += () => completed++;
            Assert.IsFalse(mount.RequestReload());
            loadout.TryConsumePistol(4);
            Assert.IsTrue(mount.RequestReload());
            Assert.IsTrue(mount.IsReloading);
            Assert.AreEqual(1f, startedDuration, 0.001f);
            Assert.AreEqual(1f, mount.ReloadDuration, 0.001f);
            mount.AdvanceReload(0.5f);
            Assert.AreEqual(0.5f, mount.ReloadProgress, 0.01f);
            mount.AdvanceReload(0.5f);
            Assert.IsFalse(mount.IsReloading);
            Assert.AreEqual(12, loadout.Pistol.Magazine);
            Assert.AreEqual(1, completed);
            loadout.TryConsumePistol(loadout.Pistol.Magazine);
            mount.RequestReload();
            mount.AdvanceReload(1f);
            loadout.TryConsumePistol(loadout.Pistol.Magazine);
            Assert.IsTrue(mount.IsEmpty);
            var vfx = TrackObject("Slash").AddComponent<MeleeSlashVfx>();
            vfx.Play(Vector3.zero, Vector3.forward);
            vfx.Tick(0.25f);
            Assert.IsFalse(vfx.IsPlaying);
        }

        private static float StepPose(ReloadPose pose, int steps)
        {
            var minPitch = 0f;
            for (var index = 0; index < steps; index++)
            {
                pose.Step(Step);
                minPitch = Mathf.Min(minPitch, pose.ArmEuler.x);
            }

            return minPitch;
        }

        private static void SetRef(SerializedObject target, string field, Object value) =>
            target.FindProperty(field).objectReferenceValue = value;

        private static void InvokeAwake(Component target) =>
            target.GetType().GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(target, null);

        private PlayerVisuals CreateVisuals()
        {
            var visuals = TrackObject("VisualHost").AddComponent<PlayerVisuals>();
            var rig = visuals.transform;
            var serialized = new SerializedObject(visuals);
            SetRef(serialized, "_data", _feel);
            SetRef(serialized, "_armature", rig);
            SetRef(serialized, "_spine", rig);
            SetRef(serialized, "_gunArm", rig);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            InvokeAwake(visuals);
            return visuals;
        }

        private GameObject CreateEnemy(Vector3 position)
        {
            var enemy = TrackObject("Enemy");
            enemy.layer = EnemyLayer;
            enemy.transform.position = position;
            enemy.AddComponent<SphereCollider>();
            var health = enemy.AddComponent<HealthComponent>();
            InvokeAwake(health);
            health.ResetHealth(100);
            enemy.AddComponent<FakeActor>();
            Physics.SyncTransforms();
            return enemy;
        }

        private WeaponMount CreateMount(out WeaponLoadout loadout)
        {
            var mount = TrackObject("Mount").AddComponent<WeaponMount>();
            loadout = new WeaponLoadout(new StoryInventory());
            loadout.SetPistolCapacity(12, 12);
            mount.BindAmmo(loadout, 1f);
            return mount;
        }

        private GameObject TrackObject(string name)
        {
            var instance = new GameObject(name);
            _created.Add(instance);
            return instance;
        }

        private sealed class FakeActor : MonoBehaviour, IStaggerable, IAimSource
        {
            public StaggerImpulse LastImpulse { get; private set; }
            public bool IsAiming => true;
            public Vector3 AimDirection => Vector3.forward;
            public Transform Body { get; set; }

            public void Stagger(StaggerImpulse impulse) => LastImpulse = impulse;
        }
    }
}
