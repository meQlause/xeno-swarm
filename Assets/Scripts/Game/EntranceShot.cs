using System;
using UnityEngine;

namespace ALS.Game
{
    [Serializable]
    public struct EntranceShot
    {
        [SerializeField]
        private float _distance;

        [SerializeField]
        private float _height;

        [SerializeField]
        private float _aimHeight;

        [SerializeField]
        private float _seconds;

        public EntranceShot(float distance, float height, float aimHeight, float seconds)
        {
            _distance = distance;
            _height = height;
            _aimHeight = aimHeight;
            _seconds = seconds;
        }

        public float Seconds => _seconds;

        public Pose Place(Vector3 subject, Vector3 viewer)
        {
            var side = Vector3.ProjectOnPlane(viewer - subject, Vector3.up).normalized;
            var eye = subject + (side * _distance) + (Vector3.up * _height);
            var aim = subject + (Vector3.up * _aimHeight);
            return new Pose(eye, Quaternion.LookRotation(aim - eye));
        }
    }
}
