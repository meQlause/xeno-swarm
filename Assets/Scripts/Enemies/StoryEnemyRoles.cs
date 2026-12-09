namespace ALS.Enemies
{
    internal static class StoryEnemyRoles
    {
        internal static float Health(StoryEnemyKind kind)
        {
            return kind switch
            {
                StoryEnemyKind.Spitter => 0.85f,
                StoryEnemyKind.Sporeling => 0.48f,
                StoryEnemyKind.Carapace => 2.5f,
                StoryEnemyKind.Hollow => 1.4f,
                StoryEnemyKind.Mimic => 3.8f,
                _ => 1f,
            };
        }

        internal static float Speed(StoryEnemyKind kind)
        {
            return kind switch
            {
                StoryEnemyKind.Spitter => 0.78f,
                StoryEnemyKind.Burrower => 1.22f,
                StoryEnemyKind.Sporeling => 1.35f,
                StoryEnemyKind.Carapace => 0.61f,
                StoryEnemyKind.Stalker => 1.35f,
                StoryEnemyKind.Hollow => 0.89f,
                StoryEnemyKind.Mimic => 1.42f,
                _ => 1f,
            };
        }

        internal static float Damage(StoryEnemyKind kind)
        {
            return kind switch
            {
                StoryEnemyKind.Sporeling => 0.53f,
                StoryEnemyKind.Carapace => 1.45f,
                StoryEnemyKind.Mimic => 1.8f,
                _ => 1f,
            };
        }
    }
}
