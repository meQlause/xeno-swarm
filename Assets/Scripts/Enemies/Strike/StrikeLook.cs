using UnityEngine;

namespace ALS.Enemies
{
    [CreateAssetMenu(menuName = "ALS/Strike Look", fileName = "Strike")]
    public sealed class StrikeLook : ScriptableObject
    {
        [SerializeField]
        private StampEffect _gather;

        [SerializeField]
        private StampEffect _tell;

        [SerializeField]
        private StampEffect _strike;

        [SerializeField]
        private StampEffect _flourish;

        [SerializeField]
        private StampEffect _wake;

        [SerializeField]
        private Material _warning;

        [SerializeField]
        private Material _fill;

        [SerializeField]
        private float _gatherForward;

        [SerializeField]
        private float _gatherHeight = 1f;

        [SerializeField]
        private float _strikeForward;

        [SerializeField]
        private float _strikeHeight;

        [SerializeField]
        private float _spacing = 1.6f;

        [SerializeField]
        private float _sweepSeconds = 0.2f;

        [SerializeField]
        private float _contactSeconds;

        [SerializeField]
        private StrikeSound _windUpSound;

        [SerializeField]
        private StrikeSound _strikeSound;

        [SerializeField]
        private bool _leavesCloud;

        public StampEffect Gather => _gather;

        public StampEffect Tell => _tell;

        public StampEffect Strike => _strike;

        public StampEffect Flourish => _flourish;

        public StampEffect Wake => _wake;

        public Material Warning => _warning;

        public Material Fill => _fill;

        public float Spacing => _spacing;

        public float SweepSeconds => _sweepSeconds;

        public StrikeSound WindUpSound => _windUpSound;

        public StrikeSound StrikeSound => _strikeSound;

        public bool LeavesCloud => _leavesCloud;

        internal float ClipRate(float windUpSeconds)
        {
            return _contactSeconds > 0f && windUpSeconds > 0f ? _contactSeconds / windUpSeconds : 1f;
        }

        internal Pose GatherPose(Transform body) => PoseAt(body, _gatherForward, _gatherHeight);

        internal Pose StrikePose(Transform body) => PoseAt(body, _strikeForward, _strikeHeight);

        private static Pose PoseAt(Transform body, float forward, float height)
        {
            return new Pose(body.position + (body.forward * forward) + (Vector3.up * height), body.rotation);
        }
    }
}
