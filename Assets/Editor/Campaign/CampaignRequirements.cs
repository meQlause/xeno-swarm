using System;
using System.Linq;

namespace ALS.Editor.Campaign
{
    internal static class CampaignRequirements
    {
        internal static string[] For(CampaignSceneData plan, string key)
        {
            return plan.Index <= 4 ? EarlyRequirements(plan.Index, key) : LaterRequirements(plan, key);
        }

        private static string[] EarlyRequirements(int chapter, string key)
        {
            return (chapter, key) switch
            {
                (2, "E10") => new[] { "PY1" },
                (2, "exit") => new[] { "BR1" },
                (3, "E9") => new[] { "RB1" },
                (4, "E14") => new[] { "ChaseFinish" },
                _ => Array.Empty<string>(),
            };
        }

        private static string[] LaterRequirements(CampaignSceneData plan, string key)
        {
            if (plan.Index == 8)
            {
                return key switch
                {
                    "E12" => new[] { "reactor" },
                    "E13" or "E14" => new[] { "membrane" },
                    _ => Array.Empty<string>(),
                };
            }

            return (plan.Index, key) switch
            {
                (5, "E14") => plan.Features.Where(feature => feature.Kind == "gate").Select(item => item.Key).ToArray(),
                (6, "exit") => new[] { "GREEN" },
                (6, "E9" or "E10" or "SB12") => new[] { "lyra:ch6" },
                (7, "E12") => new[] { "G5" },
                _ => Array.Empty<string>(),
            };
        }
    }
}
