using System;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public struct NarrationTiming
    {
        [SerializeField]
        private float _baseSeconds;

        [SerializeField]
        private float _secondsPerCharacter;

        [SerializeField]
        private float _shortestSeconds;

        [SerializeField]
        private float _longestSeconds;

        public NarrationTiming(float baseSeconds, float secondsPerCharacter, float shortest, float longest)
        {
            _baseSeconds = baseSeconds;
            _secondsPerCharacter = secondsPerCharacter;
            _shortestSeconds = shortest;
            _longestSeconds = longest;
        }

        public float BaseSeconds => _baseSeconds;

        public float SecondsPerCharacter => _secondsPerCharacter;

        public float ShortestSeconds => _shortestSeconds;

        public float LongestSeconds => _longestSeconds;
    }
}
