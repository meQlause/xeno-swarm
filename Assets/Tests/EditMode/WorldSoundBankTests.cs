using ALS.Audio;
using ALS.Editor;
using NUnit.Framework;
using UnityEditor;

namespace ALS.Tests.EditMode
{
    public class WorldSoundBankTests
    {
        [Test]
        public void EveryWorldSoundIsInTheBankWithItsClip()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>("Assets/Data/Audio/SoundBank.asset");
            foreach (var sound in WorldSounds.All)
            {
                Assert.IsNotNull(bank[sound.Sound], sound.Sound.ToString());
                Assert.IsNotNull(
                    AssetDatabase.LoadAssetAtPath<UnityEngine.AudioClip>("Assets/Audio/SFX/" + sound.Clips[0] + ".wav"),
                    sound.Clips[0]
                );
            }
        }
    }
}
