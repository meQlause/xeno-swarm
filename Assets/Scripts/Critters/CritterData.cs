using UnityEngine;

namespace ALS.Critters
{
    [CreateAssetMenu(menuName = "ALS/Critters/Critter Data", fileName = "CritterData")]
    public class CritterData : ScriptableObject
    {
        [SerializeField]
        private float _cullDistance = 40f;

        [SerializeField]
        private Vector2 _orbitRadius = new Vector2(3f, 7f);

        [SerializeField]
        private Vector2 _orbitHeight = new Vector2(4f, 7f);

        [SerializeField]
        private Vector2 _angularSpeed = new Vector2(0.25f, 0.6f);

        [SerializeField]
        private float _bobAmplitude = 0.3f;

        [SerializeField]
        private float _bobFrequency = 1.2f;

        [SerializeField]
        private float _wanderRadius = 6f;

        [SerializeField]
        private float _wanderSpeed = 1.2f;

        [SerializeField]
        private Vector2 _wanderPause = new Vector2(1f, 3f);

        [SerializeField]
        private float _fleeRadius = 5f;

        [SerializeField]
        private float _fleeSpeed = 5f;

        [SerializeField]
        private float _calmSeconds = 2.5f;

        [SerializeField]
        private float _turnSharpness = 10f;

        public float CullDistance => _cullDistance;
        public Vector2 OrbitRadius => _orbitRadius;
        public Vector2 OrbitHeight => _orbitHeight;
        public Vector2 AngularSpeed => _angularSpeed;
        public float BobAmplitude => _bobAmplitude;
        public float BobFrequency => _bobFrequency;
        public float WanderRadius => _wanderRadius;
        public float WanderSpeed => _wanderSpeed;
        public Vector2 WanderPause => _wanderPause;
        public float FleeRadius => _fleeRadius;
        public float FleeSpeed => _fleeSpeed;
        public float CalmSeconds => _calmSeconds;
        public float TurnSharpness => _turnSharpness;
    }
}
