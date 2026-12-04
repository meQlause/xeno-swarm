using UnityEngine;

namespace ALS.Core
{
    public interface IAimSource
    {
        bool IsAiming { get; }

        Vector3 AimDirection { get; }

        Transform Body { get; }
    }
}
