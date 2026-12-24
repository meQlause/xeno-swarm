using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public static class SceneRestart
    {
        public static void Reload() => SceneTravel.Load(SceneManager.GetActiveScene().name);

        public static void LoadMenu()
        {
            if (GameModeRules.CanReturnToMenu(Application.CanStreamedLevelBeLoaded(GameModeRules.MainMenuScene)))
            {
                SceneTravel.Load(GameModeRules.MainMenuScene);
                return;
            }

            Application.Quit();
        }
    }
}
