using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    [CreateAssetMenu(menuName = "ALS/Story/Cutscene Data", fileName = "CutsceneData")]
    public class CutsceneData : ScriptableObject
    {
        [SerializeField]
        private NarrationTiming _timing = new NarrationTiming(1.4f, 0.05f, 2.2f, 6.5f);

        [SerializeField]
        private float _reach = 40f;

        [SerializeField]
        private float _blendSeconds = 1.3f;

        [SerializeField]
        private float _lookSeconds = 1.2f;

        [SerializeField]
        private float _aftermathSeconds = 2f;

        [SerializeField]
        private float _charactersPerSecond = 40f;

        [SerializeField]
        private float _graceSeconds = 0.8f;

        [SerializeField]
        private float _pushInSpeed = 0.9f;

        [SerializeField]
        private Material _particle;

        [SerializeField]
        private EffectStyle[] _styles = Array.Empty<EffectStyle>();

        [SerializeField]
        private CrawlTiming _crawl = new CrawlTiming(4.2f, 1f, 1.3f);

        [SerializeField]
        private Vector3 _crawlOffset = new Vector3(4.6f, 0f, 4f);

        [SerializeField]
        private float _closeUp = 0.9f;

        [SerializeField]
        private EntranceShot _entrance = new EntranceShot(13f, 2.2f, 3.4f, 3f);

        [SerializeField]
        private GameObject _ghost;

        [SerializeField]
        private float _ghostReach = 4f;

        [SerializeField]
        private Color _ghostColor = new Color(0.55f, 0.85f, 1f);

        [SerializeField]
        private float _ghostGlow = 6f;

        [SerializeField]
        private float _lureReach = 1.8f;

        [SerializeField]
        private Color _lureColor = new Color(1f, 0.78f, 0.55f);

        public GameObject Ghost => _ghost;

        public float GhostReach => _ghostReach;

        public Color GhostColor => _ghostColor;

        public float GhostGlow => _ghostGlow;

        public float LureReach => _lureReach;

        public Color LureColor => _lureColor;

        public float PushInSpeed => _pushInSpeed;

        public Material Particle => _particle;

        public CrawlTiming Crawl => _crawl;

        public Vector3 CrawlOffset => _crawlOffset;

        public float CloseUp => _closeUp;

        public EntranceShot Entrance => _entrance;

        public NarrationTiming Timing => _timing;

        public float CharactersPerSecond => _charactersPerSecond;

        public float GraceSeconds => _graceSeconds;

        public float Reach => _reach;

        public float BlendSeconds => _blendSeconds;

        public float LookSeconds => _lookSeconds;

        public float AftermathSeconds => _aftermathSeconds;

        public bool TryStyle(NarrationEffect kind, out EffectStyle style)
        {
            var index = (int)kind - 1;
            var found = index >= 0 && index < _styles.Length;
            style = found ? _styles[index] : default;
            return found;
        }
    }
}
