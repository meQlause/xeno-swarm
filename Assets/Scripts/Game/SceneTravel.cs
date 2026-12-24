using ALS.Core;
using ALS.Streaming;
using ALS.UI;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public static class SceneTravel
    {
        public static void Load(string scene)
        {
            DOTween.KillAll();
            var operation = SceneManager.LoadSceneAsync(scene);
            if (operation == null)
            {
                return;
            }

            PauseStreaming();
            Time.timeScale = 0f;
            LoadingScreen.Follow(operation, SceneTitles.For(scene), () => Time.timeScale = 1f);
        }

        private static void PauseStreaming()
        {
            var streamer = Object.FindAnyObjectByType<ZoneStreamer>();
            if (streamer != null)
            {
                streamer.enabled = false;
            }
        }
    }
}
