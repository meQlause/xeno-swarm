using System;
using ALS.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Video;

namespace ALS.Tests.EditMode
{
    public class NarrationScriptTests
    {
        [Test]
        public void EveryChapterHasNarration()
        {
            for (var chapter = 1; chapter <= 8; chapter++)
            {
                var asset = Resources.Load<TextAsset>("Story/ch" + chapter);
                Assert.IsNotNull(asset, "ch" + chapter);
                var opening = chapter == 1 ? "Zone_A1" : "SB1";
                Assert.IsTrue(NarrationScript.FromJson(asset.text).TryFind(opening, out var beat), "ch" + chapter);
                Assert.IsNotEmpty(beat.Lines);
            }
        }

        [Test]
        public void EveryBossChapterNarratesTheAftermath()
        {
            var aftermaths = new[] { "2:BOSS", "3:BOSS", "4:E14", "5:E14", "7:E12", "8:E14" };
            foreach (var aftermath in aftermaths)
            {
                var parts = aftermath.Split(':');
                var asset = Resources.Load<TextAsset>("Story/ch" + parts[0]);
                Assert.IsTrue(
                    NarrationScript.FromJson(asset.text).TryFind("after:" + parts[1], out var beat),
                    aftermath
                );
                Assert.IsTrue(beat.IsDelayed, aftermath);
            }
        }

        [TestCase("lyra:ch6")]
        [TestCase("E9")]
        public void TheEmbraceNarratesBothHalves(string beatKey)
        {
            var asset = Resources.Load<TextAsset>("Story/ch6");
            Assert.IsTrue(NarrationScript.FromJson(asset.text).TryFind(beatKey, out var beat), beatKey);
            Assert.IsNotEmpty(beat.Lines);
        }

        [Test]
        public void TheLastBossOpensTheEndingFilmBeforeTheFarewell()
        {
            var script = NarrationScript.FromJson(Resources.Load<TextAsset>("Story/ch8").text);
            Assert.IsTrue(script.TryFind("after:E14", out var beat));
            Assert.IsTrue(beat.HasFilm);
            Assert.IsNotNull(Resources.Load<VideoClip>("Story/" + beat.Film), beat.Film);
            Assert.IsNotNull(Resources.Load<TextAsset>("Story/" + beat.Film.ToLowerInvariant()), beat.Film);
            Assert.IsNotEmpty(beat.Lines);
        }

        [Test]
        public void ABeatWithoutAFilmHasNone()
        {
            var script = NarrationScript.FromJson("{\"_beats\":[{\"_zone\":\"SB1\",\"_lines\":[\"Hello\"]}]}");
            Assert.IsTrue(script.TryFind("SB1", out var beat));
            Assert.IsFalse(beat.HasFilm);
        }

        [Test]
        public void EveryStoryStopOnTheRouteHasNarration()
        {
            for (var chapter = 2; chapter <= 8; chapter++)
            {
                var script = NarrationScript.FromJson(Resources.Load<TextAsset>("Story/ch" + chapter).text);
                var steps = RouteScript.FromJson(Resources.Load<TextAsset>("Story/route" + chapter).text).Steps;
                var stops = Array.FindAll(steps, step => step.Key.StartsWith("SB", StringComparison.Ordinal));
                Assert.IsNotEmpty(stops);
                foreach (var stop in stops)
                {
                    Assert.IsTrue(script.TryFind(stop.Key, out _), $"ch{chapter} {stop.Key}");
                    Assert.IsTrue(stop.IsPassable, $"ch{chapter} {stop.Key}");
                }
            }
        }

        [Test]
        public void MissingScriptFindsNothing() => Assert.IsFalse(NarrationScript.FromJson(null).TryFind("SB1", out _));

        [Test]
        public void CaptionsShowOnlyInsideTheirWindow()
        {
            var json = "{\"_captions\":[{\"_start\":1,\"_end\":2,\"_text\":\"Hello\"}]}";
            var track = CaptionTrack.FromJson(json);
            Assert.AreEqual("Hello", track.TextAt(1.5f));
            Assert.AreEqual(string.Empty, track.TextAt(2.5f));
        }
    }
}
