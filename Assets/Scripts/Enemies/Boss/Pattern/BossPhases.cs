namespace ALS.Enemies
{
    public sealed class BossPhases
    {
        private readonly float[] _shares;

        public BossPhases(float[] shares)
        {
            _shares = shares;
        }

        public int Index { get; private set; }

        public bool TryAdvance(float healthShare)
        {
            if (Index >= _shares.Length || healthShare > _shares[Index])
            {
                return false;
            }

            Index++;
            return true;
        }
    }
}
