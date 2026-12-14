using ALS.Core;
using NUnit.Framework;
using UnityEngine;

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
