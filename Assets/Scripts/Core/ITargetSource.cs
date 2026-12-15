using UnityEngine;

namespace ALS.Core
{
    public interface ITargetSource
    {
        int Count { get; }

        Vector3 PositionAt(int index);
    }
}
