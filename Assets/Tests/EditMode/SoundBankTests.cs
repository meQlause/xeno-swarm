using System;
using System.Collections.Generic;
using ALS.Audio;
using ALS.Core;
using ALS.Editor;
using ALS.Game;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class SoundBankTests
    {
        private const string BankPath = "Assets/Data/Audio/SoundBank.asset";
        private const string FeelPath = "Assets/Data/Weapons/HeavyFeel.asset";
        private const string ClipFolder = "Assets/Audio/SFX/";
        private const string UnlicensedFolder = "SFX_ElevenLabs_TEST";

        private static readonly HashSet<SoundId> _reloadIds = new HashSet<SoundId>
        {
            SoundId.ReloadMag,
            SoundId.ReloadShell,
            SoundId.ReloadCanister,
            SoundId.ReloadHeavy,
            SoundId.ReloadTech,
        };

        [Test]
        public void BankHoldsOneSoundPerId()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(BankPath);
            Assert.AreEqual(Enum.GetValues(typeof(SoundId)).Length, bank.Count);
        }

        [Test]
        public void EverySoundIsAssignedWithClips()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(BankPath);
            foreach (SoundId id in Enum.GetValues(typeof(SoundId)))
            {
                var data = bank[id];
                Assert.IsNotNull(data, id.ToString());
                Assert.IsNotEmpty(data.Clips, id.ToString());
                AssertAllClipsValid(data, id);
            }
        }

        [Test]
        public void NoClipComesFromTheUnlicensedFolder()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(BankPath);
            foreach (SoundId id in Enum.GetValues(typeof(SoundId)))
            {
                foreach (var clip in bank[id].Clips)
                {
                    StringAssert.DoesNotContain(UnlicensedFolder, AssetDatabase.GetAssetPath(clip));
                }
            }
        }

        [Test]
        public void EveryWeaponHasUniqueFireAndReloadSoundInFeel()
        {
            var feel = AssetDatabase.LoadAssetAtPath<HeavyFeel>(FeelPath);
            Assert.IsNotNull(feel);
            var seenFire = new HashSet<SoundId>();
            AssertWeaponEntry(feel, WeaponIds.Pistol, seenFire);
            foreach (var spec in HeavySpecsExtra.Combined())
            {
                AssertWeaponEntry(feel, spec.WeaponId, seenFire);
            }
        }

        [Test]
        public void HeavyAudioDefinitionsHaveUniqueFireSoundsAndValidClips()
        {
            var seenFire = new HashSet<SoundId>();
            AssertSoundGroup(HeavySounds.All, seenFire, true);
            AssertSoundGroup(HeavySoundsExtra.All, seenFire, true);
            AssertSoundGroup(HeavySounds.Reloads, null, false);
            Assert.AreEqual(13, seenFire.Count);
        }

        private static void AssertAllClipsValid(SoundData data, SoundId id)
        {
            foreach (var clip in data.Clips)
            {
                Assert.IsNotNull(clip, id.ToString());
            }
        }

        private static void AssertWeaponEntry(HeavyFeel feel, string weaponId, HashSet<SoundId> seenFire)
        {
            var entry = feel.Find(weaponId);
            Assert.IsNotNull(entry, weaponId);
            Assert.IsTrue(seenFire.Add(entry.Sound), weaponId + " duplicate fire sound " + entry.Sound);
            Assert.IsTrue(_reloadIds.Contains(entry.ReloadSound), weaponId + " invalid reload " + entry.ReloadSound);
        }

        private static void AssertSoundGroup(HeavySound[] sounds, HashSet<SoundId> seenFire, bool requireReload)
        {
            foreach (var sound in sounds)
            {
                if (seenFire != null)
                {
                    Assert.IsTrue(seenFire.Add(sound.Sound), sound.WeaponId);
                }

                if (requireReload)
                {
                    Assert.IsTrue(_reloadIds.Contains(sound.ReloadSound), sound.WeaponId);
                }

                AssertClipsExist(sound);
            }
        }

        private static void AssertClipsExist(HeavySound sound)
        {
            Assert.IsNotEmpty(sound.Clips, sound.Sound.ToString());
            foreach (var clipName in sound.Clips)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(ClipFolder + clipName + ".wav");
                Assert.IsNotNull(clip, clipName);
            }
        }
    }
}
