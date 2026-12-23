using System;
using System.Collections.Generic;
using ALS.Audio;
using ALS.Enemies;
using ALS.Game;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class StrikeSoundsTests
    {
        [Test]
        public void EveryStrikeSoundHasItsOwnClip()
        {
            var seen = new HashSet<SoundId>();
            foreach (StrikeSound sound in Enum.GetValues(typeof(StrikeSound)))
            {
                if (sound != StrikeSound.None)
                {
                    Assert.IsTrue(seen.Add(StrikeSounds.IdOf(sound)), sound.ToString());
                }
            }
        }
    }
}
