using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    [DefaultExecutionOrder(100)]
    public class CrawlOut : MonoBehaviour
    {
        private const float ProneDegrees = 82f;
        private const float Lift = 0.25f;
        private const float ReachDegrees = -150f;
        private const float ReachSwing = 35f;
        private const float LegSwing = 22f;
        private const float KneeBend = 40f;

        private PlayerController _controller;
        private CharacterController _body;
        private Transform _armature;
        private Transform[] _arms;
        private Transform[] _legs;
        private Transform[] _knees;
        private CrawlTiming _timing;
        private Vector3 _from;
        private Vector3 _to;
        private float _elapsed;

        public bool IsCrawling { get; private set; }

        public void Begin(Vector3 from, CrawlTiming timing)
        {
            Collect();
            _timing = timing;
            _to = transform.position;
            _from = new Vector3(from.x, _to.y, from.z);
            _elapsed = 0f;
            IsCrawling = true;
            _controller.Face(_to + (_to - _from));
            _controller.enabled = false;
            _body.enabled = false;
            transform.SetPositionAndRotation(_from, Quaternion.LookRotation(_to - _from));
        }

        public void Finish()
        {
            if (!IsCrawling)
            {
                return;
            }

            IsCrawling = false;
            transform.position = _to;
            _body.enabled = true;
            _controller.enabled = true;
        }

        private static Transform[] Pair(Transform[] bones, string left, string right)
        {
            return new[]
            {
                Array.Find(bones, bone => bone.name == left),
                Array.Find(bones, bone => bone.name == right),
            };
        }

        private void Collect()
        {
            _controller = GetComponent<PlayerController>();
            _body = GetComponent<CharacterController>();
            _armature = GetComponentInChildren<PlayerVisuals>().Armature;
            var bones = GetComponentsInChildren<Transform>();
            _arms = Pair(bones, "upper_arm.L", "upper_arm.R");
            _legs = Pair(bones, "upper_leg.L", "upper_leg.R");
            _knees = Pair(bones, "lower_leg.L", "lower_leg.R");
        }

        private void LateUpdate()
        {
            if (!IsCrawling)
            {
                return;
            }

            _elapsed += Time.deltaTime;
            if (CrawlRules.IsDone(_elapsed, _timing))
            {
                Finish();
                return;
            }

            transform.position = Vector3.Lerp(_from, _to, CrawlRules.Travel(_elapsed, _timing));
            Pose(CrawlRules.Prone(_elapsed, _timing), CrawlRules.Stroke(_elapsed, _timing));
        }

        private void Pose(float prone, float stroke)
        {
            for (var side = 0; side < _arms.Length; side++)
            {
                var swing = side == 0 ? stroke : -stroke;
                Bend(_arms[side], (ReachDegrees + (swing * ReachSwing)) * prone);
                Bend(_legs[side], swing * LegSwing * prone);
                Bend(_knees[side], Mathf.Max(0f, -swing) * KneeBend * prone);
            }

            _armature.RotateAround(transform.position, transform.right, ProneDegrees * prone);
            _armature.position += Vector3.up * (Lift * prone);
        }

        private void Bend(Transform bone, float degrees)
        {
            if (bone != null)
            {
                bone.rotation = Quaternion.AngleAxis(degrees, transform.right) * bone.rotation;
            }
        }
    }
}
