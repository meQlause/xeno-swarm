using System;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public class Caption
    {
        [SerializeField]
        private float _start;

        [SerializeField]
        private float _end;

        [SerializeField]
        private string _text;

        public string Text => _text;

        public bool Covers(float seconds) => seconds >= _start && seconds < _end;
    }
}
