namespace ALS.Enemies
{
    public static class ContactShadowRules
    {
        public static bool ShowsContactShadow(StoryEnemyKind kind) => kind != StoryEnemyKind.Sporeling;
    }
}
