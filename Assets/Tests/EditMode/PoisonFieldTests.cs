using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class PoisonFieldTests
    {
        private readonly SporeTuning _tuning = new SporeTuning();
        private PoisonField _field;

        [SetUp]
        public void Create() => _field = new PoisonField(_tuning);

        [Test]
        public void OverlappingCloudsStingOncePerTick()
        {
            _field.Release(Vector3.zero);
            _field.Release(Vector3.right);
            Assert.IsTrue(_field.Tick(_tuning.TickSeconds));
            Assert.IsFalse(_field.Tick(_tuning.TickSeconds * 0.5f));
            Assert.IsTrue(_field.Tick(_tuning.TickSeconds * 0.5f));
        }

        [Test]
        public void OnlyPlayersInsideACloudAreCovered()
        {
            _field.Release(Vector3.zero);
            Assert.IsTrue(_field.Covers(new Vector3(_tuning.Radius - 0.1f, 3f, 0f)));
            Assert.IsFalse(_field.Covers(Vector3.right * (_tuning.Radius + 0.1f)));
        }

        [Test]
        public void CloudsDisperse()
        {
            _field.Release(Vector3.zero);
            Assert.IsFalse(_field.Tick(_tuning.Seconds + 0.1f));
            Assert.AreEqual(0, _field.Count);
            Assert.IsFalse(_field.Covers(Vector3.zero));
        }
    }
}
