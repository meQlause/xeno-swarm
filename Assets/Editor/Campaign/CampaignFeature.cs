using System;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    [Serializable]
    internal sealed class CampaignFeature
    {
        [SerializeField]
        private string _key;

        [SerializeField]
        private string _kind;

        [SerializeField]
        private string _asset;

        [SerializeField]
        private string[] _requires;

        [SerializeField]
        private string _prompt;

        [SerializeField]
        private string _message;

        [SerializeField]
        private Vector3 _position;

        [SerializeField]
        private Vector3 _size;

        [SerializeField]
        private Vector3[] _trail;

        [SerializeField]
        private float _speed;

        [SerializeField]
        private int _damage;

        [SerializeField]
        private float _yaw;

        internal string Key => _key;
        internal string Kind => _kind;
        internal string Asset => _asset;
        internal string[] Requires => _requires;
        internal string Prompt => _prompt;
        internal string Message => _message;
        internal Vector3 Position => _position;
        internal Vector3 Size => _size;
        internal Vector3[] Trail => _trail;
        internal float Speed => _speed;
        internal int Damage => _damage;
        internal float Yaw => _yaw;
    }
}
