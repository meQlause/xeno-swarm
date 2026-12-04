using System.Collections.Generic;
using UnityEngine;

namespace ALS.Atmosphere
{
    public sealed class VegetationAreaSet
    {
        private readonly List<TextAsset> _sources = new List<TextAsset>();
        private readonly List<VegetationData> _areas = new List<VegetationData>();

        public int Count => _areas.Count;

        public int LargestCellCount { get; private set; }

        public VegetationData this[int index] => _areas[index];

        public bool Add(TextAsset data)
        {
            if (data == null || _sources.Contains(data))
            {
                return false;
            }

            var area = new VegetationData(data.bytes);
            _sources.Add(data);
            _areas.Add(area);
            LargestCellCount = Mathf.Max(LargestCellCount, area.Grid.CellCount);
            return true;
        }

        public bool Remove(TextAsset data)
        {
            var index = _sources.IndexOf(data);
            if (index < 0)
            {
                return false;
            }

            _sources.RemoveAt(index);
            _areas.RemoveAt(index);
            return true;
        }
    }
}
