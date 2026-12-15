using ALS.Net;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class CoopEntryRulesTests
    {
        private const ushort DefaultPort = 7777;

        [Test]
        public void ValidAddressWithEmptyPortUsesDefaultPort()
        {
            var entry = CoopEntryRules.Validate("203.0.113.5", string.Empty, DefaultPort);
            Assert.IsTrue(entry.IsValid);
            Assert.AreEqual(DefaultPort, entry.Port);
        }

        [Test]
        public void AddressAndPortAreTrimmed()
        {
            var entry = CoopEntryRules.Validate("  10.0.0.2 ", " 9000 ", DefaultPort);
            Assert.IsTrue(entry.IsValid);
            Assert.AreEqual("10.0.0.2", entry.Address);
            Assert.AreEqual(9000, entry.Port);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase(null)]
        [TestCase("localhost")]
        [TestCase("1.2.3")]
        [TestCase("1.2.3.4.5")]
        [TestCase("256.1.1.1")]
        [TestCase("1.2.3.x")]
        [TestCase("1..3.4")]
        [TestCase("1.2.3.4:7777")]
        [TestCase("1111.2.3.4")]
        public void BadAddressIsRejectedWithAddressMessage(string text)
        {
            var entry = CoopEntryRules.Validate(text, string.Empty, DefaultPort);
            Assert.IsFalse(entry.IsValid);
            Assert.AreEqual(CoopEntryRules.AddressMessage, entry.Message);
        }

        [TestCase("0")]
        [TestCase("65536")]
        [TestCase("-1")]
        [TestCase("abc")]
        [TestCase("123456")]
        public void BadPortIsRejectedWithPortMessage(string text)
        {
            var entry = CoopEntryRules.Validate("127.0.0.1", text, DefaultPort);
            Assert.IsFalse(entry.IsValid);
            Assert.AreEqual(CoopEntryRules.PortMessage, entry.Message);
        }

        [TestCase("1", 1)]
        [TestCase("65535", 65535)]
        public void PortBoundsAreAccepted(string text, int expected)
        {
            var entry = CoopEntryRules.Validate("127.0.0.1", text, DefaultPort);
            Assert.IsTrue(entry.IsValid);
            Assert.AreEqual(expected, entry.Port);
        }
    }
}
