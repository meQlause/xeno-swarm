using ALS.Core;
using ALS.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class StoryDialogueTests
    {
        private const string Narrator = "KAI";
        private const int LongestLine = 110;
        private const int LongestSpeaker = 9;

        [TestCase("Suar itu... Lyra, itu kamu?", Narrator, "Suar itu... Lyra, itu kamu?")]
        [TestCase("[LYRA] Kamu tahu lagunya.", "LYRA", "Kamu tahu lagunya.")]
        [TestCase("[LYRA?] Dia milik kami.", "LYRA?", "Dia milik kami.")]
        [TestCase("[LYRA", Narrator, "[LYRA")]
        [TestCase("", Narrator, "")]
        public void ATagInFrontOfTheLineNamesItsSpeaker(string line, string speaker, string text)
        {
            var spoken = SpokenLine.Parse(line, Narrator);
            Assert.AreEqual(speaker, spoken.Speaker);
            Assert.AreEqual(text, spoken.Text);
        }

        [Test]
        public void TheNamePlateFollowsTheSpeakerAndReturnsToKai()
        {
            var view = NarrationView.Create(1f);
            try
            {
                var plate = view.transform.Find("Dialogue/Name").GetComponentInChildren<TMP_Text>(true);
                view.Open(true);
                view.Say("[LYRA] Kamu tahu lagunya.");
                Assert.AreEqual("LYRA", plate.text);
                view.Say("Lyra?");
                Assert.AreEqual(Narrator, plate.text);
            }
            finally
            {
                Object.DestroyImmediate(view.gameObject);
            }
        }

        [TestCase(1, "memory_02")]
        [TestCase(1, "memory_03")]
        [TestCase(2, "S1")]
        [TestCase(2, "S12")]
        [TestCase(3, "S7")]
        [TestCase(3, "S13")]
        [TestCase(4, "S4")]
        [TestCase(4, "S14")]
        [TestCase(5, "S5")]
        [TestCase(5, "S18")]
        [TestCase(6, "S4")]
        [TestCase(6, "S10")]
        [TestCase(7, "S2")]
        [TestCase(7, "S12")]
        [TestCase(8, "S2")]
        public void LyraSpeaksFromHerMemories(int chapter, string pickup)
        {
            var beat = Beat(chapter, "pickup:" + pickup);
            foreach (var line in beat.Lines)
            {
                var spoken = SpokenLine.Parse(line, Narrator);
                Assert.AreEqual("LYRA", spoken.Speaker);
                Assert.LessOrEqual(spoken.Text.Length, LongestLine, line);
            }
        }

        [TestCase(1, "Zone_A1")]
        [TestCase(1, "Zone_A4")]
        [TestCase(1, "first:Ember")]
        [TestCase(2, "SB1")]
        [TestCase(2, "SB3")]
        [TestCase(3, "SB14")]
        [TestCase(5, "SB4")]
        [TestCase(6, "SB18")]
        [TestCase(7, "after:E12")]
        [TestCase(8, "seen:Mimic")]
        public void EveryLineFitsTheDialogueBox(int chapter, string key)
        {
            foreach (var line in Beat(chapter, key).Lines)
            {
                var spoken = SpokenLine.Parse(line, Narrator);
                Assert.IsNotEmpty(spoken.Text, line);
                Assert.LessOrEqual(spoken.Text.Length, LongestLine, line);
                Assert.LessOrEqual(spoken.Speaker.Length, LongestSpeaker, line);
            }
        }

        private static NarrationBeat Beat(int chapter, string key)
        {
            var script = NarrationScript.FromJson(Resources.Load<TextAsset>("Story/ch" + chapter).text);
            Assert.IsTrue(script.TryFind(key, out var beat), $"ch{chapter} {key}");
            Assert.IsNotEmpty(beat.Lines);
            return beat;
        }
    }
}
