namespace ALS.Game
{
    public static class SpawnSlots
    {
        public static int Pick(int start, bool[] isSealed)
        {
            for (var offset = 0; offset < isSealed.Length; offset++)
            {
                var slot = (start + offset) % isSealed.Length;
                if (!isSealed[slot])
                {
                    return slot;
                }
            }

            return -1;
        }
    }
}
