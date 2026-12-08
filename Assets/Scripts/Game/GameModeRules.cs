using ALS.Core;

namespace ALS.Game
{
    public static class GameModeRules
    {
        public const string MainMenuScene = "MainMenu";
        public const string StoryScene = "Ch1_Wreck";
        public const string WaveScene = "CrashSite";

        public static string SceneFor(GameModeKind mode)
        {
            return mode == GameModeKind.SinglePlayer ? StoryScene : WaveScene;
        }

        public static string BestWaveLabel(int bestWave)
        {
            return bestWave > 0 ? "BEST WAVE  " + bestWave : "BEST WAVE  --";
        }

        public static bool CanReturnToMenu(bool hasMenuScene)
        {
            return hasMenuScene;
        }
    }
}
