using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class EffectLayer
    {
        [SerializeField]
        private ParticleSystem _system;

        [SerializeField]
        private float _burst;

        [SerializeField]
        private float _rate;

        [SerializeField]
        private bool _turnsWithHeading;

        [SerializeField]
        private float _tilt;

        private float _owedBurst;
        private float _owedFlow;

        internal void Burst(float yawDegrees) => Emit(Take(ref _owedBurst, _burst), yawDegrees);

        internal void Flow(float deltaTime, float yawDegrees)
        {
            Emit(Take(ref _owedFlow, _rate * deltaTime), yawDegrees);
        }

        private static int Take(ref float owed, float amount)
        {
            owed += amount;
            var count = Mathf.FloorToInt(owed);
            owed -= count;
            return count;
        }

        private void Emit(int count, float yawDegrees)
        {
            if (count <= 0)
            {
                return;
            }

            if (_turnsWithHeading)
            {
                _system.Emit(new ParticleSystem.EmitParams { rotation3D = new Vector3(0f, yawDegrees, _tilt) }, count);
                return;
            }

            _system.Emit(count);
        }
    }
}
