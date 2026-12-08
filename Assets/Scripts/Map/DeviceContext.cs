using System;

namespace ALS.Map
{
    public readonly struct DeviceContext
    {
        public DeviceContext(Func<int, bool> spendScrap)
        {
            SpendScrap = spendScrap;
        }

        public Func<int, bool> SpendScrap { get; }
    }
}
