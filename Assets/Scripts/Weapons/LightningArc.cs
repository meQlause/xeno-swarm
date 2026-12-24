using System;
using ALS.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Weapons
{
    public class LightningArc : MonoBehaviour
    {
        private const float TipWidth = 0.45f;

        private readonly IRandomSource _random = new UnityRandomSource();

        [SerializeField]
        private Material _material;

        [SerializeField]
        private LightningStrand[] _strands;

        [SerializeField]
        [Min(3)]
        private int _pointCount = 10;

        [SerializeField]
        private float _lifeSeconds = 0.22f;

        [SerializeField]
        private float _jitterSeconds = 0.045f;

        [SerializeField]
        [Range(0f, 0.5f)]
        private float _sway = 0.09f;

        private Action<LightningArc> _release;
        private Vector3[] _points;
        private LineRenderer[] _lines;
        private LightningSpan _span;
        private float _age;
        private float _jitterLeft;

        public void Initialize(Action<LightningArc> release)
        {
            _release = release;
            _points = new Vector3[_pointCount];
            _lines = new LineRenderer[_strands.Length];
            for (var index = 0; index < _strands.Length; index++)
            {
                _lines[index] = CreateLine(_strands[index].Color);
            }
        }

        public void Show(Vector3 start, Vector3 end)
        {
            _span = new LightningSpan(start, end, _sway);
            _age = 0f;
            Redraw();
        }

        private LineRenderer CreateLine(Color color)
        {
            var line = new GameObject("Strand", typeof(LineRenderer)).GetComponent<LineRenderer>();
            line.transform.SetParent(transform, false);
            line.sharedMaterial = _material;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.startWidth = 1f;
            line.endWidth = TipWidth;
            line.startColor = color;
            line.endColor = color;
            line.positionCount = _pointCount;
            return line;
        }

        private void Update()
        {
            _age += Time.deltaTime;
            if (_age >= _lifeSeconds)
            {
                _release(this);
                return;
            }

            _jitterLeft -= Time.deltaTime;
            if (_jitterLeft <= 0f)
            {
                Redraw();
            }
        }

        private void Redraw()
        {
            _jitterLeft = _jitterSeconds;
            var strength = 1f - (_age / _lifeSeconds);
            for (var index = 0; index < _strands.Length; index++)
            {
                LightningPath.Fill(_points, _span, _random);
                _lines[index].SetPositions(_points);
                _lines[index].widthMultiplier = _strands[index].Width * strength;
            }
        }
    }
}
