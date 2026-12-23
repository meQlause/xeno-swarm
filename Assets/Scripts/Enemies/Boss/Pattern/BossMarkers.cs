using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Enemies
{
    internal sealed class BossMarkers
    {
        private const float Lift = 0.09f;
        private const float FullTurn = 360f;
        private const float RingInner = 0.88f;

        private readonly Material _material;
        private readonly List<MeshFilter> _slots = new List<MeshFilter>();
        private readonly Dictionary<float, Mesh> _cones = new Dictionary<float, Mesh>();
        private readonly Mesh _lane = GroundShapes.Lane();
        private readonly Mesh _circle = GroundShapes.Sector(FullTurn, 0f);
        private readonly Mesh _ring = GroundShapes.Sector(FullTurn, RingInner);

        internal BossMarkers(Material material)
        {
            _material = material;
        }

        internal void Show(List<BossArea> areas)
        {
            for (var index = 0; index < areas.Count; index++)
            {
                Place(index, areas[index]);
            }

            HideFrom(areas.Count);
        }

        internal void Show(BossArea area)
        {
            Place(0, area);
            HideFrom(1);
        }

        internal void Clear() => HideFrom(0);

        private void Place(int index, BossArea area)
        {
            if (index == _slots.Count)
            {
                _slots.Add(CreateSlot());
            }

            var slot = _slots[index];
            var isLane = area.Shape == BossShape.Lanes || area.Shape == BossShape.Dash;
            slot.sharedMesh = MeshFor(area);
            var body = slot.transform;
            body.SetPositionAndRotation(area.Origin + (Vector3.up * Lift), Quaternion.LookRotation(area.Heading));
            body.localScale = new Vector3(isLane ? area.Width : area.Reach, 1f, area.Reach);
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
                BossShape.Ring => _ring,
                BossShape.Cone => ConeFor(area.Width),
                _ => _circle,
            };
        }

        private Mesh ConeFor(float degrees)
        {
            if (!_cones.TryGetValue(degrees, out var cone))
            {
                cone = GroundShapes.Sector(degrees, 0f);
                _cones.Add(degrees, cone);
            }

            return cone;
        }

        private MeshFilter CreateSlot()
        {
            var slot = new GameObject("BossMarker");
            var renderer = slot.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return slot.AddComponent<MeshFilter>();
        }
    }
}
