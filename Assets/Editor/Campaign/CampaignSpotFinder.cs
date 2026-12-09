using System.Collections.Generic;
using ALS.Game;
using ALS.Player;
using ALS.Streaming;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    internal readonly struct CampaignSpotFinder
    {
        private const float MinAvoidDistance = 8f;
        private const float MinSpacing = 6f;
        private const float MaxSlopeDegrees = 25f;

        private readonly Terrain _terrain;
        private readonly List<Vector3> _avoid;
        private readonly List<Vector3> _anchors;
        private readonly List<Vector3> _water;

        private CampaignSpotFinder(Terrain terrain, List<Vector3> avoid, List<Vector3> anchors, List<Vector3> water)
        {
            _terrain = terrain;
            _avoid = avoid;
            _anchors = anchors;
            _water = water;
        }

        internal static CampaignSpotFinder Create(Terrain terrain)
        {
            var avoid = new List<Vector3>();
            var anchors = new List<Vector3>();
            var water = new List<Vector3>();
            AddPositions<Checkpoint>(avoid, anchors);
            AddPositions<PlayerRespawn>(avoid, null);
            AddPositions<ChapterDevice>(avoid, null);
            AddPositions<ChapterPursuit>(avoid, null);
            AddPositions<ChapterZone>(avoid, anchors);
            AddPositions<ChapterWater>(null, water);
            return new CampaignSpotFinder(terrain, avoid, anchors, water);
        }

        internal Vector3 Ground(Vector3 position) => CampaignTerrain.Ground(_terrain, position);

        internal Vector3 FindSpot(StreamingArea area, bool preferWater, List<Vector3> placed)
        {
            var center = PickAnchor(area, preferWater);
            for (var radius = 10f; radius <= 42f; radius += 8f)
            {
                for (var step = 0; step < 12; step++)
                {
                    var angle = (step + (placed.Count * 0.37f)) * (Mathf.PI / 6f);
                    var offset = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                    var candidate = Ground(center + offset);
                    if (IsValidSpot(area.Bounds, candidate, placed))
                    {
                        return candidate;
                    }
                }
            }

            return Ground(new Vector3(area.Bounds.center.x, 0f, area.Bounds.center.y));
        }

        private static void AddPositions<TComponent>(List<Vector3> primary, List<Vector3> secondary)
            where TComponent : Component
        {
            foreach (var item in Object.FindObjectsByType<TComponent>(FindObjectsInactive.Include))
            {
                var position = item.transform.position;
                primary?.Add(position);
                secondary?.Add(position);
            }
        }

        private static bool TryFindInside(List<Vector3> points, Rect bounds, out Vector3 match)
        {
            for (var index = 0; index < points.Count; index++)
            {
                if (bounds.Contains(new Vector2(points[index].x, points[index].z)))
                {
                    match = points[index];
                    return true;
                }
            }

            match = Vector3.zero;
            return false;
        }

        private static bool IsClear(List<Vector3> points, Vector3 candidate, float minDistance)
        {
            var sqrMin = minDistance * minDistance;
            for (var index = 0; index < points.Count; index++)
            {
                var delta = points[index] - candidate;
                delta.y = 0f;
                if (delta.sqrMagnitude < sqrMin)
                {
                    return false;
                }
            }

            return true;
        }

        private Vector3 PickAnchor(StreamingArea area, bool preferWater)
        {
            if (preferWater && TryFindInside(_water, area.Bounds, out var waterSpot))
            {
                return waterSpot;
            }

            if (TryFindInside(_anchors, area.Bounds, out var anchor))
            {
                return anchor;
            }

            return new Vector3(area.Bounds.center.x, 0f, area.Bounds.center.y);
        }

        private bool IsValidSpot(Rect bounds, Vector3 candidate, List<Vector3> placed)
        {
            if (!bounds.Contains(new Vector2(candidate.x, candidate.z)))
            {
                return false;
            }

            if (SlopeAt(candidate) > MaxSlopeDegrees)
            {
                return false;
            }

            if (!IsClear(_avoid, candidate, MinAvoidDistance) || !IsClear(placed, candidate, MinSpacing))
            {
                return false;
            }

            var obstacleMask = ~((1 << LayerMask.NameToLayer("Ground")) | (1 << LayerMask.NameToLayer("Water")));
            return !Physics.CheckSphere(candidate + (Vector3.up * 1.1f), 1.2f, obstacleMask);
        }

        private float SlopeAt(Vector3 world)
        {
            var data = _terrain.terrainData;
            var local = world - _terrain.transform.position;
            var normX = Mathf.Clamp01(local.x / data.size.x);
            var normZ = Mathf.Clamp01(local.z / data.size.z);
            return data.GetSteepness(normX, normZ);
        }
    }
}
