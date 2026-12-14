using System;

namespace ALS.Core
{
    public static class RouteRules
    {
        public static int Current(RouteStep[] steps, Func<string, bool> isDone)
        {
            var furthest = Array.FindLastIndex(steps, step => isDone(step.Key));
            for (var index = 0; index < steps.Length; index++)
            {
                var isPassed = steps[index].IsPassable && index < furthest;
                if (!isDone(steps[index].Key) && !isPassed)
                {
                    return index;
                }
            }

            return -1;
        }
    }
}
