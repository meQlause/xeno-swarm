using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public static class SceneRestart
    {
        public static void Reload()
        {
            DOTween.KillAll();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public static void LoadMenu()
        {
            DOTween.KillAll();
            if (GameModeRules.CanReturnToMenu(Application.CanStreamedLevelBeLoaded(GameModeRules.MainMenuScene)))
            {
                SceneManager.LoadScene(GameModeRules.MainMenuScene);
                return;
            }

            Application.Quit();
        }
    }
}
