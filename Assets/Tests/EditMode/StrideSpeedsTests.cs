using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class StrideSpeedsTests
    {
        private const float Delta = 0.001f;
        private static readonly StrideSpeeds _strides = new StrideSpeeds(6f, 3f, 2f);

        [Test]
        public void UsesTheStrideOfEachDirection()
        {
            Assert.AreEqual(6f, _strides.Along(Vector3.forward * 4f), Delta);
            Assert.AreEqual(3f, _strides.Along(Vector3.back * 4f), Delta);
            Assert.AreEqual(2f, _strides.Along(Vector3.left * 4f), Delta);
        }

        [Test]
        public void BlendsBetweenDirections()
        {
            Assert.AreEqual(4f, _strides.Along(new Vector3(1f, 0f, 1f)), Delta);
        }
    }
}
