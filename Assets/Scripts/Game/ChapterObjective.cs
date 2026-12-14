using System.Collections.Generic;
using ALS.Core;
using ALS.Enemies;
using UnityEngine;

namespace ALS.Game
{
    public static class ChapterObjective
    {
        private const string CampaignCompleteId = "campaign:complete";

        public static bool TryFind(
            ChapterDirector director,
            BossSpawner bosses,
            Vector3 playerPosition,
            out Vector3 targetPosition
        )
        {
            if (bosses != null && bosses.TryGetActivePosition(out targetPosition))
            {
                return true;
            }

            if (director == null || director.Progress == null)
            {
                targetPosition = default;
                return false;
            }

            if (director.Route != null && director.Route.TryTarget(out targetPosition))
            {
                return true;
            }

            if (TryFindPrimary(director, playerPosition, out targetPosition))
            {
                return true;
            }

            return TryFindZone(director, playerPosition, true, out targetPosition);
        }

        public static bool TryPickNearest(
            Vector3 playerPosition,
            IReadOnlyList<ObjectiveCandidate> candidates,
            out Vector3 targetPosition
        )
        {
            var primary = PickBest(playerPosition, candidates, false);
            if (primary.HasValue)
            {
                targetPosition = primary.Value;
                return true;
            }

            var fallback = PickBest(playerPosition, candidates, true);
            targetPosition = fallback.GetValueOrDefault();
            return fallback.HasValue;
        }

        public static ObjectiveCandidate ToCandidate(ChapterZone zone, StoryProgress progress)
        {
            if (zone.IsExit)
            {
                var hasRequirement = !string.IsNullOrEmpty(zone.ExitRequirement);
                var requirementMet = !hasRequirement || progress.IsCompleted(zone.ExitRequirement);
                var isDone = progress.IsCompleted(CampaignCompleteId) || progress.IsCompleted(zone.ZoneId);
                var available = !isDone && zone.CanEnter(progress) && requirementMet;
                return new ObjectiveCandidate(zone.transform.position, available, true, hasRequirement);
            }

            var isObjective = zone.HasEncounter || zone.BossHealth > 0 || zone.IsStory;
            var isAvailable = isObjective && !progress.IsCompleted(zone.ZoneId) && zone.CanEnter(progress);
            return new ObjectiveCandidate(zone.transform.position, isAvailable, false, false);
        }

        private static Vector3? PickBest(
            Vector3 playerPosition,
            IReadOnlyList<ObjectiveCandidate> candidates,
            bool fallbackOnly
        )
        {
            Vector3? best = null;
            var bestDistSq = float.MaxValue;
            for (var index = 0; index < candidates.Count; index++)
            {
                var candidate = candidates[index];
                var isFallback = candidate.IsExit && !candidate.IsGatedExit;
                if (!candidate.IsAvailable || isFallback != fallbackOnly)
                {
                    continue;
                }

                var distSq = HorizontalDistanceSq(playerPosition, candidate.Position);
                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = candidate.Position;
                }
            }

            return best;
        }

        private static bool TryFindPrimary(ChapterDirector director, Vector3 playerPosition, out Vector3 bestPosition)
        {
            var hasZone = TryFindZone(director, playerPosition, false, out var zonePos);
            var hasCheckpoint = TryFindCheckpoint(director, playerPosition, out var cpPos);
            if (
                hasZone
                && (
                    !hasCheckpoint
                    || HorizontalDistanceSq(playerPosition, zonePos) <= HorizontalDistanceSq(playerPosition, cpPos)
                )
            )
            {
                bestPosition = zonePos;
                return true;
            }

            bestPosition = cpPos;
            return hasCheckpoint;
        }

        private static bool TryFindZone(
            ChapterDirector director,
            Vector3 playerPosition,
            bool fallbackOnly,
            out Vector3 bestPosition
        )
        {
            var found = false;
            bestPosition = default;
            var bestDistSq = float.MaxValue;
            var zones = director.Zones;
            for (var index = 0; index < zones.Length; index++)
            {
                var zone = zones[index];
                if (zone == null)
                {
                    continue;
                }

                var candidate = ToCandidate(zone, director.Progress);
                var isFallback = candidate.IsExit && !candidate.IsGatedExit;
                if (!candidate.IsAvailable || isFallback != fallbackOnly)
                {
                    continue;
                }

                var distSq = HorizontalDistanceSq(playerPosition, candidate.Position);
                if (distSq < bestDistSq)
                {
                    found = true;
                    bestDistSq = distSq;
                    bestPosition = candidate.Position;
                }
            }

            return found;
        }

        private static bool TryFindCheckpoint(
            ChapterDirector director,
            Vector3 playerPosition,
            out Vector3 bestPosition
        )
        {
            var found = false;
            bestPosition = default;
            var bestDistSq = float.MaxValue;
            var checkpoints = director.Checkpoints;
            for (var index = 0; index < checkpoints.Length; index++)
            {
                var checkpoint = checkpoints[index];
                if (checkpoint == null || director.Track.IsReached(checkpoint.CheckpointId))
                {
                    continue;
                }

                var pos = checkpoint.transform.position;
                var distSq = HorizontalDistanceSq(playerPosition, pos);
                if (distSq < bestDistSq)
                {
                    found = true;
                    bestDistSq = distSq;
                    bestPosition = pos;
                }
            }

            return found;
        }

        private static float HorizontalDistanceSq(Vector3 origin, Vector3 target) =>
            Vector3.ProjectOnPlane(target - origin, Vector3.up).sqrMagnitude;
    }
}
