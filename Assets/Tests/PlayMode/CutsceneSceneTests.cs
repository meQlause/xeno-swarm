using System;
using System.Collections;
using System.IO;
using ALS.Game;
using ALS.Player;
using ALS.UI;
using NUnit.Framework;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ALS.Tests.PlayMode
{
    public class CutsceneSceneTests
    {
        [UnityTest]
        public IEnumerator NewStoryLocksKaiAndHidesTheHudWhileTheWorldKeepsMoving()
        {
            var directory = Environment.GetEnvironmentVariable("ALS_STORY_SAVE_DIRECTORY");
            if (string.IsNullOrEmpty(directory))
            {
                Assert.Ignore("Run the campaign suite with a dedicated save directory.");
            }

            File.Delete(Path.Combine(directory, StoryCampaign.SaveName));
            yield return SceneManager.LoadSceneAsync(GameModeRules.StoryScene);
            yield return WaitFor(() => UnityEngine.Object.FindAnyObjectByType<NarrationView>() != null);
            yield return WaitFor(() => SkipFilm() && GameObject.Find("CutsceneShot") != null);

            var view = UnityEngine.Object.FindAnyObjectByType<NarrationView>();
            Assert.That(view, Is.Not.Null, "Narration is not on screen");
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            var hud = UnityEngine.Object.FindAnyObjectByType<HudRoot>().GetComponentInParent<Canvas>().rootCanvas;
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(player.IsLocked, Is.True);
            Assert.That(Opacity(hud), Is.EqualTo(0f));
            Assert.That(GameObject.Find("CutsceneShot").GetComponent<CinemachineCamera>(), Is.Not.Null);
            yield return WaitFor(() => Caption(view).Length > 0);
            Assert.That(Caption(view), Does.StartWith("Lambung"));

            yield return SkipNarration(view, player);
            Assert.That(Opacity(hud), Is.EqualTo(1f));
            Assert.That(view.gameObject.activeSelf, Is.False);
            Assert.That(GameObject.Find("CutsceneShot"), Is.Null);
        }

        private static IEnumerator SkipNarration(NarrationView view, PlayerController player) =>
            WaitFor(() =>
            {
                if (view.isActiveAndEnabled)
                {
                    Skip(view);
                }

                return !player.IsLocked;
            });

        private static float Opacity(Canvas hud) =>
            hud.TryGetComponent<CanvasGroup>(out var group) ? group.alpha : 1f;

        private static string Caption(NarrationView view)
        {
            var line = view.transform.Find("Dialogue/Body/Line");
            return line == null ? string.Empty : line.GetComponent<TMP_Text>().text;
        }

        private static bool SkipFilm()
        {
            var film = UnityEngine.Object.FindAnyObjectByType<FilmView>();
            if (film != null)
            {
                Skip(UnityEngine.Object.FindAnyObjectByType<NarrationView>());
            }

            return film == null;
        }

        private static void Skip(NarrationView view)
        {
            view.transform.Find("Skip").GetComponent<Button>().onClick.Invoke();
        }

        private static IEnumerator WaitFor(Func<bool> condition)
        {
            var deadline = Time.realtimeSinceStartup + 20f;
            yield return new WaitUntil(() => condition() || Time.realtimeSinceStartup >= deadline);
            Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "Timed out");
        }
    }
}
