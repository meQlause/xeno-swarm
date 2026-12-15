namespace ALS.Net
{
    public static class CoopEntryRules
    {
        public const string AddressMessage = "Enter the server IP, for example 203.0.113.5";
        public const string PortMessage = "Port must be a number from 1 to 65535";

        private const int OctetCount = 4;
        private const int MaxOctetDigits = 3;
        private const int MaxOctetValue = 255;
        private const int MaxPortDigits = 5;
        private const int MaxPort = 65535;

        public static CoopEntry Validate(string addressText, string portText, ushort defaultPort)
        {
            var address = (addressText ?? string.Empty).Trim();
            if (!IsIpv4(address))
            {
                return new CoopEntry(address, defaultPort, AddressMessage);
            }

            var port = (portText ?? string.Empty).Trim();
            if (port.Length == 0)
            {
                return new CoopEntry(address, defaultPort, string.Empty);
            }

            return TryParsePort(port, out var value)
                ? new CoopEntry(address, value, string.Empty)
                : new CoopEntry(address, defaultPort, PortMessage);
        }

        private static bool IsIpv4(string text)
        {
            var parts = text.Split('.');
            if (parts.Length != OctetCount)
            {
                return false;
            }

            foreach (var part in parts)
            {
                if (!TryParseNumber(part, MaxOctetDigits, out var octet) || octet > MaxOctetValue)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool TryParsePort(string text, out ushort port)
        {
            port = 0;
            if (!TryParseNumber(text, MaxPortDigits, out var value) || value < 1 || value > MaxPort)
            {
                return false;
            }

            port = (ushort)value;
            return true;
        }

        private static bool TryParseNumber(string text, int maxDigits, out int value)
        {
            value = 0;
            if (text.Length == 0 || text.Length > maxDigits)
            {
                return false;
            }

            foreach (var letter in text)
            {
                if (letter < '0' || letter > '9')
                {
                    return false;
                }

                value = (value * 10) + (letter - '0');
            }

            return true;
        }
    }
}
