namespace ALS.Core
{
    public readonly struct HitReport
    {
        public HitReport(int targetId, int amount, bool isCrit)
        {
            TargetId = targetId;
            Amount = amount;
            IsCrit = isCrit;
        }

        public int TargetId { get; }

        public int Amount { get; }

        public bool IsCrit { get; }
    }
}
