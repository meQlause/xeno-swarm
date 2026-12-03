using System;
using ALS.Audio;
using NUnit.Framework;
using UnityEditor;

namespace ALS.Tests.EditMode
{
    public class SoundBankTests
    {
        private const string BankPath = "Assets/Data/Audio/SoundBank.asset";
        private const string UnlicensedFolder = "SFX_ElevenLabs_TEST";

        [Test]
        public void BankHoldsOneSoundPerId()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(BankPath);
            Assert.AreEqual(Enum.GetValues(typeof(SoundId)).Length, bank.Count);
        }

        [Test]
        public void EverySoundIsAssigned()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(BankPath);
            foreach (SoundId id in Enum.GetValues(typeof(SoundId)))
            {
                Assert.IsNotNull(bank[id], id.ToString());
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
    }
}
