using System.Collections;
using ALS.Enemies;
using ALS.Game;
using ALS.Player;
using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ALS.Tests.PlayMode
{
    public class WaveModeSmokeTests
    {
        [UnityTest]
        public IEnumerator CrashSiteSpawnsWaveShowsPistolAndAnimatesPlayer()
        {
            yield return SceneManager.LoadSceneAsync(GameModeRules.WaveScene);
            yield return null;
            yield return null;

            var player = Object.FindAnyObjectByType<PlayerController>();
            Assert.That(player, Is.Not.Null, "PlayerController missing");
            AssertAnimatorReady(player);
            AssertPistolVisible(player);
            yield return AssertRunAnimationMovesBones(player);
            yield return AssertWaveSpawnsCrawler();
        }

        private static IEnumerator AssertWaveSpawnsCrawler()
        {
            var deadline = Time.realtimeSinceStartup + 8f;
            CrawlerController crawler = null;
            yield return new WaitUntil(() =>
            {
                crawler = Object.FindAnyObjectByType<CrawlerController>();
                return crawler != null || Time.realtimeSinceStartup >= deadline;
            });
            Assert.That(crawler, Is.Not.Null, "Wave stuck: no CrawlerController spawned within 8s");
        }

        private static IEnumerator AssertRunAnimationMovesBones(PlayerController player)
        {
            var previousBg = InputSystem.settings.backgroundBehavior;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            var gamepad = InputSystem.AddDevice<Gamepad>();
            try
            {
                var bones = player.GetComponentsInChildren<Transform>(false);
                var startRotations = CaptureRotations(bones);
                var startPos = player.transform.position;
                var maxLegAngle = 0f;
                var endTime = Time.time + 0.6f;
                while (Time.time < endTime)
                {
                    InputSystem.QueueStateEvent(gamepad, new GamepadState { leftStick = new Vector2(0f, 1f) });
                    InputSystem.Update();
                    yield return null;
                    maxLegAngle = Mathf.Max(maxLegAngle, MaxLegRotationDelta(bones, startRotations));
                }

                var moved = Vector3.Distance(startPos, player.transform.position);
                Assert.That(moved, Is.GreaterThan(0.5f), $"Player did not move: {moved:F3}m");
                AssertLegsMoved(maxLegAngle, SummarizeBones(bones, startRotations));
            }
            finally
            {
                InputSystem.RemoveDevice(gamepad);
                InputSystem.settings.backgroundBehavior = previousBg;
            }
        }

        private static void AssertLegsMoved(float maxLegAngle, string boneSummary) =>
            Assert.That(
                maxLegAngle,
                Is.GreaterThan(10f),
                $"Leg run animation static: maxLegDelta={maxLegAngle:F2}deg; bones={boneSummary}"
            );

        private static Quaternion[] CaptureRotations(Transform[] bones)
        {
            var snapshot = new Quaternion[bones.Length];
            for (var index = 0; index < bones.Length; index++)
            {
                snapshot[index] = bones[index].localRotation;
            }

            return snapshot;
        }

        private static float MaxLegRotationDelta(Transform[] bones, Quaternion[] baseline)
        {
            var maxAngle = 0f;
            for (var index = 1; index < bones.Length; index++)
            {
                var boneName = bones[index].name.ToLowerInvariant();
                var isLeg =
                    boneName.Contains("leg")
                    || boneName.Contains("thigh")
                    || boneName.Contains("shin")
                    || boneName.Contains("foot")
                    || boneName.Contains("calf")
                    || boneName.Contains("knee");
                if (!isLeg)
                {
                    continue;
                }

                maxAngle = Mathf.Max(maxAngle, Quaternion.Angle(baseline[index], bones[index].localRotation));
            }

            return maxAngle;
        }

        private static string SummarizeBones(Transform[] bones, Quaternion[] baseline)
        {
            var names = new System.Text.StringBuilder();
            for (var index = 1; index < bones.Length; index++)
            {
                if (bones[index].GetComponent<Renderer>() != null)
                {
                    continue;
                }

                var angle = Quaternion.Angle(baseline[index], bones[index].localRotation);
                names.Append(bones[index].name).Append('=').Append(angle.ToString("F1")).Append(',');
            }

            return names.ToString();
        }

        private static void AssertAnimatorReady(PlayerController player)
        {
            var animator = player.GetComponentInChildren<Animator>(true);
            Assert.That(animator, Is.Not.Null, "Player Animator missing");
            Assert.That(animator.enabled, Is.True, "Player Animator disabled");
            Assert.That(animator.runtimeAnimatorController, Is.Not.Null, "AnimatorController missing");
            var clips = animator.runtimeAnimatorController.animationClips;
            Assert.That(clips.Length, Is.GreaterThanOrEqualTo(5), $"Expected >=5 clips on Player, got {clips.Length}");
        }

        private static void AssertPistolVisible(PlayerController player)
        {
            var models = player.GetComponentInChildren<HeavyModels>(true);
            Assert.That(models, Is.Not.Null, "HeavyModels missing on player");
            var pistol = models.transform.Find("SidearmPistol");
            Assert.That(pistol, Is.Not.Null, "SidearmPistol child missing");
            Assert.That(pistol.gameObject.activeInHierarchy, Is.True, "SidearmPistol inactive");
            var renderers = pistol.GetComponentsInChildren<Renderer>(false);
            Assert.That(renderers.Length, Is.GreaterThan(0), "SidearmPistol has no active renderers");
            var bounds = renderers[0].bounds;
            for (var index = 1; index < renderers.Length; index++)
            {
                bounds.Encapsulate(renderers[index].bounds);
            }

            var handDist = Vector3.Distance(bounds.center, models.transform.position);
            Assert.That(bounds.size.magnitude, Is.GreaterThan(0.15f), $"SidearmPistol too small: {bounds.size}");
            Assert.That(handDist, Is.LessThan(0.8f), $"SidearmPistol too far from hand: {handDist:F2}m");
            Assert.That(
                Mathf.Abs(pistol.forward.y),
                Is.LessThan(0.45f),
                $"SidearmPistol pointing vertically: fwd={pistol.forward}"
            );
        }
    }
}
