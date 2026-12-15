using ALS.Net;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class NetLaunchParserTests
    {
        private static readonly NetLaunch _offline = new NetLaunch(NetMode.Offline, "127.0.0.1", 7777);

        [Test]
        public void NoFlagsKeepTheFallback()
        {
            var launch = NetLaunchParser.Parse(new[] { "game.exe", "-batchmode" }, _offline);
            Assert.AreEqual(NetMode.Offline, launch.Mode);
            Assert.AreEqual("127.0.0.1", launch.Address);
            Assert.AreEqual(7777, launch.Port);
        }

        [Test]
        public void ServerFlagUsesTheFallbackPortWhenNoneFollows()
        {
            var launch = NetLaunchParser.Parse(new[] { "game.exe", "-server" }, _offline);
            Assert.AreEqual(NetMode.Server, launch.Mode);
            Assert.AreEqual(7777, launch.Port);
        }

        [Test]
        public void ServerFlagReadsAnOptionalPort()
        {
            var launch = NetLaunchParser.Parse(new[] { "-server", "9000" }, _offline);
            Assert.AreEqual(NetMode.Server, launch.Mode);
            Assert.AreEqual(9000, launch.Port);
        }

        [Test]
        public void ClientFlagReadsAddressAndPort()
        {
            var launch = NetLaunchParser.Parse(new[] { "-batchmode", "-client", "10.1.2.3", "8123" }, _offline);
            Assert.AreEqual(NetMode.Client, launch.Mode);
            Assert.AreEqual("10.1.2.3", launch.Address);
            Assert.AreEqual(8123, launch.Port);
        }

        [Test]
        public void ClientFlagWithoutPortUsesTheFallbackPort()
        {
            var launch = NetLaunchParser.Parse(new[] { "-client", "10.1.2.3" }, _offline);
            Assert.AreEqual("10.1.2.3", launch.Address);
            Assert.AreEqual(7777, launch.Port);
        }

        [Test]
        public void ClientFlagWithoutAddressIsIgnored()
        {
            var launch = NetLaunchParser.Parse(new[] { "-client" }, _offline);
            Assert.AreEqual(NetMode.Offline, launch.Mode);
        }

        [Test]
        public void ClientFlagWithBadPortFallsBack()
        {
            var launch = NetLaunchParser.Parse(new[] { "-client", "10.1.2.3", "abc" }, _offline);
            Assert.AreEqual(7777, launch.Port);
        }
    }
}
