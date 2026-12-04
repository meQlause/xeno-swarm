using ALS.Core;

namespace ALS.Game
{
    public class ActiveSlot
    {
        public Cooldown Cooldown { get; } = new Cooldown();

        public static ActiveKind Resolve(ActiveKind chosen, bool hasShockwave, bool hasEcho)
        {
            if ((chosen == ActiveKind.Shockwave && hasShockwave) || (chosen == ActiveKind.Echo && hasEcho))
            {
                return chosen;
            }

            if (hasShockwave)
            {
                return ActiveKind.Shockwave;
            }

            return hasEcho ? ActiveKind.Echo : ActiveKind.None;
        }

        public bool CanUse(ActiveKind kind)
        {
            return kind != ActiveKind.None && Cooldown.IsReady;
        }
    }
}
