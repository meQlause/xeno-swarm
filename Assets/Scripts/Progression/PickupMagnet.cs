namespace ALS.Progression
{
    public static class PickupMagnet
    {
        public static MagnetState Classify(float distance, float contactDistance, float pullRadius)
        {
            if (distance <= contactDistance)
            {
                return MagnetState.Touching;
            }

            return distance <= pullRadius ? MagnetState.Pulling : MagnetState.Idle;
        }
    }
}
