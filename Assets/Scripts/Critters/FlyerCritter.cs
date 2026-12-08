using UnityEngine;

namespace ALS.Critters
{
    public class FlyerCritter : CritterBase
    {
        [SerializeField]
        private CritterAnimDriver _anim;

        private Vector3 _center;
        private float _radius;
        private float _height;
        private float _angle;
        private float _angularSpeed;
        private float _bobClock;

        protected override void Begin()
        {
            _center = transform.position;
            _radius = Random.Range(Data.OrbitRadius.x, Data.OrbitRadius.y);
            _height = Random.Range(Data.OrbitHeight.x, Data.OrbitHeight.y);
            _angle = Random.value * Mathf.PI * 2f;
            _bobClock = Random.value * Mathf.PI * 2f;
            var speed = Random.Range(Data.AngularSpeed.x, Data.AngularSpeed.y);
            _angularSpeed = Random.value < 0.5f ? -speed : speed;
            if (_anim == null)
            {
                _anim = GetComponentInChildren<CritterAnimDriver>();
            }
        }

        protected override void Tick(float deltaTime)
        {
            _angle += _angularSpeed * deltaTime;
            _bobClock += deltaTime;
            var next = CritterRules.OrbitPosition(_center, _radius, _angle);
            next.y += _height + CritterRules.Bob(Data.BobAmplitude, Data.BobFrequency, _bobClock);
            var heading = next - transform.position;
            heading.y = 0f;
            if (heading.sqrMagnitude > Mathf.Epsilon)
            {
                transform.rotation = Quaternion.LookRotation(heading);
            }

            transform.position = next;
            _anim?.Apply(Mathf.Abs(_angularSpeed) * _radius, false, true);
        }
    }
}
