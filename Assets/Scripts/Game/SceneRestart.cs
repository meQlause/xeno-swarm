using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public static class SceneRestart
    {
        public static void Reload()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public static void LoadMenu()
        {
            if (GameModeRules.CanReturnToMenu(Application.CanStreamedLevelBeLoaded(GameModeRules.MainMenuScene)))
            {
                SceneManager.LoadScene(GameModeRules.MainMenuScene);
                return;
            }

            Application.Quit();
        }
    }
}
