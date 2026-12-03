using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class GameStateMachineTests
    {
        private GameStateMachine _machine;

        [SetUp]
        public void SetUp()
        {
            _machine = new GameStateMachine();
        }

        [Test]
        public void StartsInPlaying()
        {
            Assert.AreEqual(GameState.Playing, _machine.State);
        }

        [TestCase(GameState.Paused)]
        [TestCase(GameState.LevelUp)]
        [TestCase(GameState.GameOver)]
        public void PlayingCanEnter(GameState next)
        {
            Assert.IsTrue(_machine.TryEnter(next));
            Assert.AreEqual(next, _machine.State);
        }

        [TestCase(GameState.Paused)]
        [TestCase(GameState.LevelUp)]
        public void ReturnsToPlaying(GameState from)
        {
            _machine.TryEnter(from);
            Assert.IsTrue(_machine.TryEnter(GameState.Playing));
            Assert.AreEqual(GameState.Playing, _machine.State);
        }

        [TestCase(GameState.Paused, GameState.LevelUp)]
        [TestCase(GameState.LevelUp, GameState.Paused)]
        public void SideTransitionsBlocked(GameState from, GameState target)
        {
            _machine.TryEnter(from);
            Assert.IsFalse(_machine.TryEnter(target));
            Assert.AreEqual(from, _machine.State);
        }

        [TestCase(GameState.Paused)]
        [TestCase(GameState.LevelUp)]
        public void OtherStatesCanEndGame(GameState from)
        {
            _machine.TryEnter(from);
            Assert.IsTrue(_machine.TryEnter(GameState.GameOver));
        }

        [TestCase(GameState.Playing)]
        [TestCase(GameState.Paused)]
        [TestCase(GameState.LevelUp)]
        [TestCase(GameState.GameOver)]
        public void NothingLeavesGameOver(GameState next)
        {
            _machine.TryEnter(GameState.GameOver);
            Assert.IsFalse(_machine.TryEnter(next));
            Assert.AreEqual(GameState.GameOver, _machine.State);
        }

        [Test]
        public void SameStateIsBlocked()
        {
            Assert.IsFalse(_machine.TryEnter(GameState.Playing));
        }

        [Test]
        public void ChangedRaisedOnlyOnSuccess()
        {
            var seen = new System.Collections.Generic.List<GameState>();
            _machine.Changed += seen.Add;
            _machine.TryEnter(GameState.Paused);
            _machine.TryEnter(GameState.LevelUp);
            CollectionAssert.AreEqual(new[] { GameState.Paused }, seen);
        }
    }
}
