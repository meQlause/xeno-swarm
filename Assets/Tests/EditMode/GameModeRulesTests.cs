using ALS.Core;
using ALS.Game;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class GameModeRulesTests
    {
        [Test]
        public void SceneForMapsBothGameModes()
        {
            Assert.AreEqual(GameModeRules.StoryScene, GameModeRules.SceneFor(GameModeKind.SinglePlayer));
            Assert.AreEqual(GameModeRules.WaveScene, GameModeRules.SceneFor(GameModeKind.Wave));
            Assert.AreEqual("MainMenu", GameModeRules.MainMenuScene);
            Assert.AreEqual("Ch1_Wreck", GameModeRules.StoryScene);
            Assert.AreEqual("CrashSite", GameModeRules.WaveScene);
        }

        [Test]
        public void BestWaveLabelFormatsSavedAndEmptyValues()
        {
            Assert.AreEqual("BEST WAVE  --", GameModeRules.BestWaveLabel(0));
            Assert.AreEqual("BEST WAVE  --", GameModeRules.BestWaveLabel(-3));
            Assert.AreEqual("BEST WAVE  14", GameModeRules.BestWaveLabel(14));
        }

        [Test]
        public void CanReturnToMenuReflectsMenuSceneAvailability()
        {
            Assert.IsTrue(GameModeRules.CanReturnToMenu(true));
            Assert.IsFalse(GameModeRules.CanReturnToMenu(false));
        }
    }
}
