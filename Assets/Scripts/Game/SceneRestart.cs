using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public static class SceneRestart
    {
        public static void Reload() => SceneTravel.Go(SceneManager.GetActiveScene().name);

        public static void LoadMenu()
        {
            if (GameModeRules.CanReturnToMenu(Application.CanStreamedLevelBeLoaded(GameModeRules.MainMenuScene)))
            {
                SceneTravel.Go(GameModeRules.MainMenuScene);
                return;
            }

            Application.Quit();
        }
    }
}
