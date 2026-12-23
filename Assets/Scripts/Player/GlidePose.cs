using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    public class GlidePose
    {
        private const float GroundedWeight = 0.02f;

        private readonly GlideData _data;
        private readonly SecondOrderDynamics _blend;
        private readonly SecondOrderDynamics _travel;
        private float _bobPhase;

        public GlidePose(GlideData data)
        {
            _data = data;
            _blend = new SecondOrderDynamics(data.BlendFrequency, data.BlendDamping, 0f, Vector3.zero);
            _travel = new SecondOrderDynamics(data.TurnFrequency, data.TurnDamping, 0f, Vector3.zero);
        }

        public float Weight => Mathf.Clamp01(_blend.Value.x);

        public Quaternion Lean => Quaternion.Euler(LeanEuler);

        public Vector3 SpineEuler => -LeanEuler * _data.SpineCounter;

        public Vector3 Offset
        {
            get
            {
                var pivot = Vector3.up * _data.LeanPivotHeight;
                var height = _data.Height + (Mathf.Sin(_bobPhase) * _data.BobHeight);
                return (Vector3.up * (Mathf.Max(0f, _blend.Value.x) * height)) + pivot - (Lean * pivot);
            }
        }

        private Vector3 LeanEuler
        {
            get
            {
                var pitch = _travel.Value.z;
                var roll = -_travel.Value.x;
                return new Vector3(pitch, 0f, roll) * (_data.LeanDegrees * Weight);
            }
        }

        public void Step(float deltaTime, bool isGliding, Vector3 localVelocity)
        {
            var heading = localVelocity.normalized;
            if (isGliding && _blend.Value.x < GroundedWeight)
            {
                _travel.Snap(heading);
                _bobPhase = 0f;
            }

            _travel.Update(deltaTime, isGliding ? heading : _travel.Value);
            _blend.Update(deltaTime, isGliding ? Vector3.right : Vector3.zero);
            _bobPhase += deltaTime * _data.BobRate * 2f * Mathf.PI;
        }

        public LegAngles Leg(float side)
        {
            var stagger = side * _data.LegStagger;
            var sway = Mathf.Sin(_bobPhase + side) * _data.LegSway;
            var thigh = -_data.ThighRaise + stagger + (_travel.Value.z * _data.LegTrail);
            var knee = _data.KneeBend + stagger + sway;
            var foot = (_travel.Value.z * _data.FootTilt) - thigh - knee;
            var spread = -_travel.Value.x * _data.LegTrail;
            return new LegAngles(new Vector3(thigh, 0f, spread), knee, foot);
        }
    }
}
