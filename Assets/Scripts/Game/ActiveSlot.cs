using ALS.Core;

namespace ALS.Game
{
    public class ActiveSlot
    {
        private ActiveKind _last;

        public Cooldown Cooldown { get; } = new Cooldown();

        public bool TryUse(bool hasShockwave, bool hasEcho, out ActiveKind kind)
        {
            kind = Pick(hasShockwave, hasEcho);
            if (kind == ActiveKind.None || !Cooldown.IsReady)
            {
                return false;
            }

            _last = kind;
            return true;
        }

        private ActiveKind Pick(bool hasShockwave, bool hasEcho)
        {
            if (hasShockwave && hasEcho)
            {
                return _last == ActiveKind.Shockwave ? ActiveKind.Echo : ActiveKind.Shockwave;
            }

            if (hasShockwave)
            {
                return ActiveKind.Shockwave;
            }

            return hasEcho ? ActiveKind.Echo : ActiveKind.None;
        }
    }
}
