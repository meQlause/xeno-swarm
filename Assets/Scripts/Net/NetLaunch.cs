namespace ALS.Net
{
    public readonly struct NetLaunch
    {
        public NetLaunch(NetMode mode, string address, ushort port)
        {
            Mode = mode;
            Address = address;
            Port = port;
        }

        public NetMode Mode { get; }

        public string Address { get; }

        public ushort Port { get; }
    }
}
