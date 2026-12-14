using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public class CutsceneEffect : MonoBehaviour
    {
        private const float GroundProbe = 30f;
        private const float LightHeight = 3f;
        private const float LightRange = 22f;
        private const QueryTriggerInteraction SolidOnly = QueryTriggerInteraction.Ignore;

        private CutsceneData _data;
        private ParticleSystem _particles;
        private Light _light;
        private EffectStyle _style;
        private float _age;

        public static CutsceneEffect Create(CutsceneData data)
        {
            var root = new GameObject("CutsceneEffect");
            var effect = root.AddComponent<CutsceneEffect>();
            effect._data = data;
            effect.Build();
            root.SetActive(false);
            return effect;
        }

        public void Play(NarrationEffect kind, Vector3 spot)
        {
            Stop();
            if (!_data.TryStyle(kind, out _style))
            {
                return;
            }

            transform.position = Ground(spot);
            _age = 0f;
            gameObject.SetActive(true);
            Apply();
            _particles.Play();
        }

        public void Stop()
        {
            _particles.Clear();
            gameObject.SetActive(false);
        }

        private static Vector3 Ground(Vector3 spot)
        {
            var probe = spot + (Vector3.up * GroundProbe);
            var mask = Physics.DefaultRaycastLayers;
            var isHit = Physics.Raycast(probe, Vector3.down, out var hit, Mathf.Infinity, mask, SolidOnly);
            return isHit ? hit.point : spot;
        }

        private void Build()
        {
            _particles = gameObject.AddComponent<ParticleSystem>();
            _particles.Stop();
            var body = GetComponent<ParticleSystemRenderer>();
            body.sharedMaterial = _data.Particle;
            var shape = _particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            var fade = _particles.sizeOverLifetime;
            fade.enabled = true;
            fade.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));
            var lamp = new GameObject("Lamp");
            lamp.transform.SetParent(transform, false);
            lamp.transform.localPosition = Vector3.up * LightHeight;
            _light = lamp.AddComponent<Light>();
            _light.type = LightType.Point;
            _light.range = LightRange;
        }

        private void Apply()
        {
            var main = _particles.main;
            main.startColor = _style.Color;
            main.startSize = _style.Size;
            main.startLifetime = _style.Lifetime;
            main.startSpeed = _style.Speed;
            main.gravityModifier = _style.Gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = _particles.emission;
            emission.rateOverTime = _style.Rate;
            var shape = _particles.shape;
            shape.radius = _style.Radius;
            _light.color = _style.Color;
            _light.intensity = _style.Light;
        }

        private void Update()
        {
            _age += Time.deltaTime;
            if (_style.Pulses > 0f)
            {
                var wave = Mathf.Sin(_age * _style.Pulses * Mathf.PI * 2f);
                _light.intensity = _style.Light * Mathf.Max(0f, wave);
            }
        }
    }
}
