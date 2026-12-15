namespace ALS.Net
{
    public readonly struct CoopEntry
    {
        public CoopEntry(string address, ushort port, string message)
        {
            Address = address;
            Port = port;
            Message = message;
        }

        public string Address { get; }

        public ushort Port { get; }

        public string Message { get; }

        public bool IsValid => Message.Length == 0;
    }
}
