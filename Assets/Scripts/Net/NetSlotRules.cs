namespace ALS.Net
{
    public static class NetSlotRules
    {
        private const int FirstReliableSlot = 2;

        public static bool IsReliable(int weaponSlot)
        {
            return weaponSlot >= FirstReliableSlot;
        }

        public static int SlotFor(ulong clientId, int slotCount)
        {
            return slotCount <= 0 ? 0 : (int)(clientId % (ulong)slotCount);
        }
    }
}
