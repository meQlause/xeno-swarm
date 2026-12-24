using System;
using System.Collections.Generic;
using ALS.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Enemies
{
    internal sealed class BossMarkers
    {
        private const float FullTurn = 360f;

        private readonly Func<GameObject> _createSlot = CreateSlot;
        private readonly Func<float, Mesh> _buildCone = GroundShapes.Sector;
        private readonly float _lift;
        private readonly List<MeshRenderer> _slots = new List<MeshRenderer>();
        private readonly List<MeshFilter> _shapes = new List<MeshFilter>();
        private readonly Dictionary<float, Mesh> _cones = new Dictionary<float, Mesh>();
        private readonly Mesh _lane = GroundShapes.Lane();
        private readonly Mesh _circle = GroundShapes.Sector(FullTurn);

        internal BossMarkers(float lift)
        {
            _lift = lift;
        }

        internal void Show(IReadOnlyList<BossArea> areas, Material material, float share)
        {
            var count = material != null ? areas.Count : 0;
            for (var index = 0; index < count; index++)
            {
                Place(index, areas[index], material, share);
            }

            HideFrom(count);
        }

        internal void Show(BossArea area, Material material)
        {
            Place(0, area, material, 1f);
            HideFrom(1);
        }

        internal void Clear() => HideFrom(0);

        private static GameObject CreateSlot()
        {
            var slot = new GameObject("BossMarker", typeof(MeshFilter), typeof(MeshRenderer));
            var renderer = slot.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return slot;
        }

        private void Place(int index, BossArea area, Material material, float share)
        {
            if (index == _slots.Count)
            {
                AddSlot();
            }

            var slot = _slots[index];
            var isLane = area.Shape == BossShape.Lanes || area.Shape == BossShape.Dash;
            var reach = area.Reach * share;
            slot.sharedMaterial = material;
            _shapes[index].sharedMesh = MeshFor(area);
            var body = slot.transform;
            body.SetPositionAndRotation(area.Origin + (Vector3.up * _lift), Quaternion.LookRotation(area.Heading));
            body.localScale = new Vector3(isLane ? area.Width : reach, 1f, reach);
            slot.gameObject.SetActive(true);
        }

        private void HideFrom(int first)
        {
            for (var index = first; index < _slots.Count; index++)
            {
                _slots[index].gameObject.SetActive(false);
            }
        }

        private Mesh MeshFor(BossArea area)
        {
            return area.Shape switch
            {
                BossShape.Lanes => _lane,
                BossShape.Dash => _lane,
                BossShape.Cone => ConeFor(area.Width),
                _ => _circle,
            };
        }

        private Mesh ConeFor(float degrees)
        {
            if (!_cones.TryGetValue(degrees, out var cone))
            {
                cone = _buildCone(degrees);
                _cones.Add(degrees, cone);
            }

            return cone;
        }

        private void AddSlot()
        {
            var slot = _createSlot();
            _slots.Add(slot.GetComponent<MeshRenderer>());
            _shapes.Add(slot.GetComponent<MeshFilter>());
        }
    }
}
