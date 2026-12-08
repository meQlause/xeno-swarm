using ALS.Core;

namespace ALS.Combat
{
    public interface IStatusTarget
    {
        bool IsFrozen { get; }

        bool IsWet { get; }

        bool IsOiled { get; }

        DamageKind LastDamageKind { get; }

        void ApplyElement(DamageKind kind, float intensity);
    }
}
