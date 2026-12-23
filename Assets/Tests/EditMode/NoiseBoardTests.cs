using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class NoiseBoardTests
    {
        private NoiseBoard _board;

        [SetUp]
        public void Create() => _board = new NoiseBoard();

        [Test]
        public void OnlyNoisesThatReachTheListenerAreHeard()
        {
            _board.Emit(Vector3.right * 10f, 9f, 1f);
            Assert.IsFalse(_board.TryHear(Vector3.zero, out _));
            _board.Emit(Vector3.right * 10f, 11f, 1f);
            Assert.IsTrue(_board.TryHear(Vector3.zero, out var point));
            Assert.AreEqual(Vector3.right * 10f, point);
        }

        [Test]
        public void TheNearestNoiseWins()
        {
            _board.Emit(Vector3.right * 10f, 30f, 1f);
            _board.Emit(Vector3.left * 4f, 30f, 1f);
            _board.TryHear(Vector3.zero, out var point);
            Assert.AreEqual(Vector3.left * 4f, point);
        }

        [Test]
        public void NoisesFade()
        {
            _board.Emit(Vector3.zero, 5f, 0.2f);
            _board.Tick(0.3f);
            Assert.IsFalse(_board.TryHear(Vector3.zero, out _));
        }

        [TestCase(2.4f, 2f)]
        [TestCase(6f, 10f)]
        public void SlowStepsAreQuiet(float speed, float expected)
        {
            Assert.AreEqual(expected, new StepNoise(new HearingTuning(), _board).Radius(speed));
        }
    }
}
