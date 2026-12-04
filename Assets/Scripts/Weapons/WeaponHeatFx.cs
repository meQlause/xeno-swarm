using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class WeaponHeatFx : MonoBehaviour
    {
        private static readonly int _baseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int _emissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField]
        private HeatFxData _data;

        [SerializeField]
        private Renderer _glow;

        [SerializeField]
        private ParticleSystem _vent;

        [SerializeField]
        private ParticleSystem _readyPrefab;

        [SerializeField]
        private Transform _muzzle;

        private MaterialPropertyBlock _block;
        private EffectPool _ready;
        private Color _coolColor;
        private Color _coolEmission;
        private float _heat;
        private float _flashLeft;

        public void Bind(ISpawner spawner)
        {
            _block = new MaterialPropertyBlock();
            _coolColor = _glow.sharedMaterial.GetColor(_baseColorId);
            _coolEmission = _glow.sharedMaterial.GetColor(_emissionColorId);
            _ready = new EffectPool(_readyPrefab, _data.ReadyPoolSize, spawner);
        }

        public void SetHeat(float heat)
        {
            _heat = heat;
            Paint(_data.HotEmission);
        }

        public void Overheat()
        {
            _flashLeft = _data.FlashSeconds;
            _vent.Emit(_data.BurstCount);
            _vent.Play();
        }

        public void CoolDown()
        {
            _vent.Stop();
            _ready.Play(_muzzle.position, _muzzle.rotation);
        }

        private void Update()
        {
            _ready.Recycle();
            if (_flashLeft <= 0f)
            {
                return;
            }

            _flashLeft = Mathf.Max(0f, _flashLeft - Time.deltaTime);
            Paint(Color.Lerp(_data.HotEmission, _data.FlashEmission, _flashLeft / _data.FlashSeconds));
        }

        private void Paint(Color hotEmission)
        {
            _block.SetColor(_baseColorId, Color.Lerp(_coolColor, _data.HotColor, _heat));
            _block.SetColor(_emissionColorId, Color.Lerp(_coolEmission, hotEmission, _heat));
            _glow.SetPropertyBlock(_block);
        }
    }
}
