namespace ALS.Net
{
    public static class NetLaunchParser
    {
        private const string ServerFlag = "-server";
        private const string ClientFlag = "-client";

        public static NetLaunch Parse(string[] args, NetLaunch fallback)
        {
            for (var index = 0; index < args.Length; index++)
            {
                if (args[index] == ServerFlag)
                {
                    var port = ReadPort(args, index + 1, fallback.Port);
                    return new NetLaunch(NetMode.Server, fallback.Address, port);
                }

                if (args[index] == ClientFlag && index + 1 < args.Length)
                {
                    var port = ReadPort(args, index + 2, fallback.Port);
                    return new NetLaunch(NetMode.Client, args[index + 1], port);
                }
            }

            return fallback;
        }

        private static ushort ReadPort(string[] args, int index, ushort fallbackPort)
        {
            if (index < args.Length && ushort.TryParse(args[index], out var port))
            {
                return port;
            }

            return fallbackPort;
        }
    }
}
