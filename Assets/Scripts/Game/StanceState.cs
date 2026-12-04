namespace ALS.Game
{
    public readonly struct StanceState
    {
        public StanceState(bool isMoving, bool isStill, bool isPlanted, bool hasDancerShots)
        {
            IsMoving = isMoving;
            IsStill = isStill;
            IsPlanted = isPlanted;
            HasDancerShots = hasDancerShots;
        }

        public bool IsMoving { get; }

        public bool IsStill { get; }

        public bool IsPlanted { get; }

        public bool HasDancerShots { get; }
    }
}
