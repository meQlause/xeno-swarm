using ALS.Core;
using ALS.UI;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public static class SceneTravel
    {
        public static void Go(string scene)
        {
            DOTween.KillAll();
            var operation = SceneManager.LoadSceneAsync(scene);
            if (operation == null)
            {
                return;
            }

            Time.timeScale = 0f;
            LoadingScreen.Follow(operation, SceneTitles.For(scene), () => Time.timeScale = 1f);
        }
    }
}
