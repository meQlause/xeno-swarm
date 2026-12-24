using ALS.Game;
using ALS.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class WeaponFeelRulesTests
    {
        [Test]
        public void RecoilSpringClampsToMaxOffsetAndRecoversToZero()
        {
            var spring = new RecoilSpring(0.15f, 1f);
            spring.Kick(0.08f);
            Assert.AreEqual(0.08f, spring.Offset, 0.0001f);
            spring.Kick(0.2f);
            Assert.AreEqual(0.15f, spring.Offset, 0.0001f);
            spring.Tick(0.05f);
            Assert.AreEqual(0.1f, spring.Offset, 0.0001f);
            spring.Tick(0.2f);
            Assert.AreEqual(0f, spring.Offset, 0.0001f);
        }

        [Test]
        public void RecoilSpringIgnoresNegativeKickAndResetsCleanly()
        {
            var spring = new RecoilSpring(0.2f, 2f);
            spring.Kick(-0.1f);
            Assert.AreEqual(0f, spring.Offset);
            spring.Kick(0.12f);
            spring.Reset();
            Assert.AreEqual(0f, spring.Offset);
        }

        [Test]
        public void SpinUpTimerRampsUpWhenHeldAndDecaysSmoothlyWhenReleased()
        {
            var timer = new SpinUpTimer();
            Assert.IsFalse(timer.Tick(0.6f, true, 1.2f));
            Assert.AreEqual(0.5f, timer.Progress, 0.0001f);
            Assert.IsFalse(timer.IsReady);
            Assert.IsTrue(timer.Tick(0.6f, true, 1.2f));
            Assert.IsTrue(timer.IsReady);
            Assert.IsFalse(timer.Tick(0.3f, false, 1.2f));
            Assert.AreEqual(0.75f, timer.Progress, 0.0001f);
            timer.Reset();
            Assert.AreEqual(0f, timer.Progress);
        }

        [Test]
        public void WeaponRecoilRigPullsBackAlongLocalForwardAndRecovers()
        {
            var root = new GameObject("recoilRig");
            var rig = root.AddComponent<WeaponRecoilRig>();
            rig.Kick(0.1f);
            Assert.Less(root.transform.localPosition.z, 0f);
            rig.ResetOffset();
            Assert.AreEqual(0f, root.transform.localPosition.z, 0.0001f);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void WeaponAnimatorGuardsMissingControllerWithoutThrowing()
        {
            var root = new GameObject("weaponAnim");
            root.AddComponent<Animator>();
            var anim = root.AddComponent<WeaponAnimator>();
            Assert.DoesNotThrow(() =>
            {
                anim.PlayFire();
                anim.PlayReload(1f);
                anim.SetCharging(true);
                anim.SetSpinning(true);
                anim.SetOverheated(true);
            });
            Object.DestroyImmediate(root);
        }

        [Test]
        public void HeavyFeelEntryExposesRecoilKickMuzzleColorAndEjectsShell()
        {
            var feel = ScriptableObject.CreateInstance<HeavyFeel>();
            var serialized = new SerializedObject(feel);
            var entries = serialized.FindProperty("_entries");
            entries.arraySize = 1;
            var first = entries.GetArrayElementAtIndex(0);
            first.FindPropertyRelative("_weaponId").stringValue = "rifle";
            first.FindPropertyRelative("_recoilKick").floatValue = 0.09f;
            first.FindPropertyRelative("_muzzleColor").colorValue = Color.cyan;
            first.FindPropertyRelative("_ejectsShell").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var entry = feel.Find("rifle");
            Assert.AreEqual(0.09f, entry.RecoilKick, 0.0001f);
            Assert.AreEqual(Color.cyan, entry.MuzzleColor);
            Assert.IsTrue(entry.EjectsShell);
            Object.DestroyImmediate(feel);
        }

        [Test]
        public void HeavyModelsCachesActiveAnimatorAndRecoilRigOnShow()
        {
            var root = new GameObject("models");
            root.AddComponent<WeaponRecoilRig>();
            var rifle = new GameObject("rifle");
            rifle.transform.SetParent(root.transform);
            var rifleAnim = rifle.AddComponent<WeaponAnimator>();
            var models = root.AddComponent<HeavyModels>();
            var serialized = new SerializedObject(models);
            var entries = serialized.FindProperty("_models");
            entries.arraySize = 1;
            entries.GetArrayElementAtIndex(0).FindPropertyRelative("_weaponId").stringValue = "rifle";
            entries.GetArrayElementAtIndex(0).FindPropertyRelative("_model").objectReferenceValue = rifle;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            models.Show("rifle");
            Assert.AreSame(rifleAnim, models.ActiveAnimator);
            Assert.IsNotNull(models.Recoil);
            models.Show(string.Empty);
            Assert.IsNull(models.ActiveAnimator);
            Object.DestroyImmediate(root);
        }
    }
}
