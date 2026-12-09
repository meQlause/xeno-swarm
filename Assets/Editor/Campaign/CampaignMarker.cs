using System;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    [Serializable]
    internal sealed class CampaignMarker
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private string _kind;

        [SerializeField]
        private string _area;

        [SerializeField]
        private string _label;

        [SerializeField]
        private Vector3 _position;

        [SerializeField]
        private float _radius;

        [SerializeField]
        private int _count;

        [SerializeField]
        private Vector3[] _spawns;

        [SerializeField]
        private float[] _schedule;

        [SerializeField]
        private float _duration;

        [SerializeField]
        private string[] _enemyKinds;

        internal string MarkerId => _id;
        internal string Kind => _kind;
        internal string Area => _area;
        internal string Label => _label;
        internal Vector3 Position => _position;
        internal float Radius => _radius;
        internal int Count => _count;
        internal Vector3[] Spawns => _spawns;
        internal float[] Schedule => _schedule;
        internal float Duration => _duration;
        internal string[] EnemyKinds => _enemyKinds;
    }
}
