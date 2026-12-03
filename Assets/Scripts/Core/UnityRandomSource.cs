using UnityEngine;

namespace ALS.Core
{
    public class UnityRandomSource : IRandomSource
    {
        private const float LargestBelowOne = 0.99999994f;

        public float NextValue()
        {
            return Mathf.Min(Random.value, LargestBelowOne);
        }
    }
}
