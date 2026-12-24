using System.Collections;
using System.Linq;
using ALS.Core;
using ALS.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ALS.Tests.PlayMode
{
    public class EmbraceSceneTests
    {
        private const float Stride = 6f;
        private const int Directions = 8;

        [UnityTest]
        public IEnumerator TheMimicComesWhereverKaiStandsAfterMeetingTheFigure()
        {
            yield return SceneManager.LoadSceneAsync(StoryCampaign.SceneForChapter("ch6"));
            var progress = new StoryProgress(null);
            var embrace = Object.FindObjectsByType<ChapterZone>().Single(zone => zone.ZoneId == "E9");
            var route = RouteScript.FromJson(Resources.Load<TextAsset>("Story/route6").text);
            var figure = route.Steps.Single(step => step.IsLure);
            var centre = new Vector3(figure.WorldX, 0f, figure.WorldZ);
            var reach = Resources.Load<CutsceneData>("Story/CutsceneData").LureReach + Stride;
            var entries = 0;
            embrace.Entered += _ => entries++;
            embrace.Tick(centre, embrace.CanEnter(progress));
            Assert.That(entries, Is.Zero);

            progress.Complete(figure.Key);
            for (var turn = 0; turn < Directions; turn++)
            {
                embrace.Restore(entries > 0);
                var angle = 360f / Directions * turn;
                var spot = centre + (Quaternion.Euler(0f, angle, 0f) * Vector3.forward * reach);
                embrace.Tick(spot, embrace.CanEnter(progress));
                Assert.That(entries, Is.EqualTo(turn + 1), $"{spot}");
            }
        }
    }
}
