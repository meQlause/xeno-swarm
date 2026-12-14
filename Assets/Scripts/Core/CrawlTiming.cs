using System;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public struct CrawlTiming
    {
        [SerializeField]
        private float _crawlSeconds;

        [SerializeField]
        private float _standSeconds;

        [SerializeField]
        private float _strokesPerSecond;

        public CrawlTiming(float crawlSeconds, float standSeconds, float strokesPerSecond)
        {
            _crawlSeconds = crawlSeconds;
            _standSeconds = standSeconds;
            _strokesPerSecond = strokesPerSecond;
        }

        public float CrawlSeconds => _crawlSeconds;

        public float StandSeconds => _standSeconds;

        public float StrokesPerSecond => _strokesPerSecond;
    }
}
