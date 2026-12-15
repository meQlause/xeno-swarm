namespace ALS.Net
{
    public static class NetSlotRules
    {
        public static int SlotFor(ulong clientId, int slotCount)
        {
            return slotCount <= 0 ? 0 : (int)(clientId % (ulong)slotCount);
        }
    }
}
