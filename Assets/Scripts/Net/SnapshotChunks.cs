using System;

namespace ALS.Net
{
    public static class SnapshotChunks
    {
        public static int PacketCount(int entryCount, int entriesPerPacket)
        {
            return entriesPerPacket <= 0 ? 0 : (entryCount + entriesPerPacket - 1) / entriesPerPacket;
        }

        public static int EntriesIn(int packetIndex, int entryCount, int entriesPerPacket)
        {
            return Math.Clamp(entryCount - (packetIndex * entriesPerPacket), 0, entriesPerPacket);
        }
    }
}
