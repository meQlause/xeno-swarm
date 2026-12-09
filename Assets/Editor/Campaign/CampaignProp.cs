using System;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    [Serializable]
    internal sealed class CampaignProp
    {
        [SerializeField]
        private string _asset;

        [SerializeField]
        private Vector3 _position;

        [SerializeField]
        private float _yaw;

        [SerializeField]
        private float _scale;

        internal string Asset => _asset;
        internal Vector3 Position => _position;
        internal float Yaw => _yaw;
        internal float Scale => _scale;
    }
}
