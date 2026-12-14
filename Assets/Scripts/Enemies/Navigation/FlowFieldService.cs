using UnityEngine;

namespace ALS.Navigation
{
    public class FlowFieldService : MonoBehaviour
    {
        [SerializeField]
        private NavSettings _settings;

        private Transform _target;
        private GridBaker _baker;
        private Bounds _dirty;
        private bool _isDirty;
        private float _timer;
        private Vector3 _center;
        private int _lastCell = -1;

        public FlowLayer CrawlerLayer { get; private set; }

        public FlowLayer BossLayer { get; private set; }

        public bool IsWalkableAt(Vector3 world)
        {
            return CrawlerLayer != null && CrawlerLayer.Grid.IsWalkableAt(world);
        }

        public void Bind(Transform target)
        {
            _target = target;
            _baker = new GridBaker(_settings);
            var cells = Mathf.CeilToInt(_settings.HalfExtent * 2f / _settings.CellSize);
            var origin = new Vector3(-_settings.HalfExtent, 0f, -_settings.HalfExtent);
            CrawlerLayer = CreateLayer(origin, cells, _settings.CrawlerRadius);
            BossLayer = CreateLayer(origin, cells, _settings.BossRadius);
            BakeEverything();
            Rebuild();
        }

        public void Recentre(Vector3 center)
        {
            _center = center;
            CrawlerLayer.Grid.Recentre(center);
            BossLayer.Grid.Recentre(center);
            BakeEverything();
            Rebuild();
        }

        public void MarkDirty(Vector3 position)
        {
            var area = new Bounds(position, Vector3.one * _settings.RebakePadding * 2f);
            if (_isDirty)
            {
                _dirty.Encapsulate(area);
            }
            else
            {
                _dirty = area;
            }

            _isDirty = true;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            var cell = CrawlerLayer.Grid.ToCell(_target.position);
            if (_timer < _settings.UpdateSeconds || (!_isDirty && cell == _lastCell))
            {
                return;
            }

            if (_isDirty)
            {
                _baker.Bake(CrawlerLayer, _dirty);
                _baker.Bake(BossLayer, _dirty);
                _isDirty = false;
            }

            Rebuild();
        }

        private void BakeEverything()
        {
            var everything = new Bounds(_center, Vector3.one * _settings.HalfExtent * 2f);
            _baker.Bake(CrawlerLayer, everything);
            _baker.Bake(BossLayer, everything);
        }

        private FlowLayer CreateLayer(Vector3 origin, int cells, float radius)
        {
            var grid = new NavGrid(origin, _settings.CellSize, cells, cells);
            return new FlowLayer(grid, radius, _settings.DirectRange);
        }

        private void Rebuild()
        {
            _timer = 0f;
            _lastCell = CrawlerLayer.Grid.ToCell(_target.position);
            CrawlerLayer.Field.Rebuild(_lastCell);
            BossLayer.Field.Rebuild(_lastCell);
        }
    }
}
