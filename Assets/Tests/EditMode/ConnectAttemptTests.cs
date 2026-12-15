using ALS.Net;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class ConnectAttemptTests
    {
        private const float Timeout = 10f;

        [Test]
        public void StartsConnecting()
        {
            Assert.AreEqual(ConnectPhase.Connecting, new ConnectAttempt(Timeout).Phase);
        }

        [Test]
        public void FailsAfterTimeout()
        {
            var attempt = new ConnectAttempt(Timeout);
            attempt.Tick(Timeout - 1f);
            Assert.AreEqual(ConnectPhase.Connecting, attempt.Phase);
            attempt.Tick(1f);
            Assert.AreEqual(ConnectPhase.Failed, attempt.Phase);
        }

        [Test]
        public void ConnectedIgnoresTimeout()
        {
            var attempt = new ConnectAttempt(Timeout);
            attempt.MarkConnected();
            attempt.Tick(Timeout * 2f);
            Assert.AreEqual(ConnectPhase.Connected, attempt.Phase);
        }

        [Test]
        public void LossBeforeConnectFails()
        {
            var attempt = new ConnectAttempt(Timeout);
            attempt.MarkLost();
            Assert.AreEqual(ConnectPhase.Failed, attempt.Phase);
        }

        [Test]
        public void LossAfterConnectIsLost()
        {
            var attempt = new ConnectAttempt(Timeout);
            attempt.MarkConnected();
            attempt.MarkLost();
            Assert.AreEqual(ConnectPhase.Lost, attempt.Phase);
        }

        [Test]
        public void ConnectAfterFailureStaysFailed()
        {
            var attempt = new ConnectAttempt(Timeout);
            attempt.MarkLost();
            attempt.MarkConnected();
            Assert.AreEqual(ConnectPhase.Failed, attempt.Phase);
        }
    }
}
