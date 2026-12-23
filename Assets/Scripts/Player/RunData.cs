using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    [CreateAssetMenu(menuName = "ALS/Run Data", fileName = "RunData")]
    public class RunData : ScriptableObject
    {
        [Header("Weapon carry")]
        [SerializeField]
        private float _raiseSeconds = 0.09f;

        [SerializeField]
        private float _lowerSeconds = 0.32f;

        [SerializeField]
        private float _returnSeconds = 0.4f;

        [SerializeField]
        private float _restSeconds = 0.35f;

        [SerializeField]
        private float _swingDistance = 0.035f;

        [SerializeField]
        private float _swingDegrees = 5f;

        [Header("Run body")]
        [SerializeField]
        private float _minimumSpeed = 1.2f;

        [SerializeField]
        private float _blendSeconds = 0.2f;

        [SerializeField]
        private float _strideReach = 0.7f;

        [SerializeField]
        private float _leanDegrees = 9f;

        [SerializeField]
        private float _hipTwist = 5f;

        [SerializeField]
        private float _chestTwist = 13f;

        [SerializeField]
        private float _chestRoll = 3f;

        [SerializeField]
        private float _aimSwayScale = 0.55f;

        [SerializeField]
        private float _groundDrop = 0.11f;

        [SerializeField]
        private float _bounceHeight = 0.05f;

        [SerializeField]
        private float _headSteady = 0.85f;

        [Header("Carry grips")]
        [SerializeField]
        private CarryGrip _oneHand = new CarryGrip(
            new Vector3(0f, -0.08f, 0.39f),
            new Vector3(24f, -46f, 0f),
            new Vector3(-0.1f, -0.03f, 0f)
        );

        [SerializeField]
        private CarryGrip _rifle = new CarryGrip(
            new Vector3(0.2f, -0.14f, 0.38f),
            new Vector3(-32f, -62f, 0f),
            new Vector3(-0.02f, -0.03f, 0.22f)
        );

        [SerializeField]
        private CarryGrip _hipHeavy = new CarryGrip(
            new Vector3(0.22f, -0.18f, 0.39f),
            new Vector3(8f, -55f, 0f),
            new Vector3(-0.1f, 0.06f, 0.2f)
        );

        [SerializeField]
        private CarryGrip _shoulderMount = new CarryGrip(
            new Vector3(0.2f, -0.15f, 0.39f),
            new Vector3(-34f, -60f, 0f),
            new Vector3(-0.04f, -0.05f, 0.22f)
        );

        [SerializeField]
        private CarryGrip _techBraced = new CarryGrip(
            new Vector3(0.16f, -0.13f, 0.39f),
            new Vector3(-24f, -58f, 0f),
            new Vector3(-0.08f, -0.03f, 0.18f)
        );

        public float RaiseSeconds => _raiseSeconds;

        public float LowerSeconds => _lowerSeconds;

        public float ReturnSeconds => _returnSeconds;

        public float RestSeconds => _restSeconds;

        public float SwingDistance => _swingDistance;

        public float SwingDegrees => _swingDegrees;

        public float MinimumSpeed => _minimumSpeed;

        public float BlendSeconds => _blendSeconds;

        public float StrideReach => _strideReach;

        public float LeanDegrees => _leanDegrees;

        public float HipTwist => _hipTwist;

        public float ChestTwist => _chestTwist;

        public float ChestRoll => _chestRoll;

        public float AimSwayScale => _aimSwayScale;

        public float GroundDrop => _groundDrop;

        public float BounceHeight => _bounceHeight;

        public float HeadSteady => _headSteady;

        public CarryGrip GripFor(WeaponHoldStyle style)
        {
            return style switch
            {
                WeaponHoldStyle.TwoHandRifle => _rifle,
                WeaponHoldStyle.HipHeavy => _hipHeavy,
                WeaponHoldStyle.ShoulderMount => _shoulderMount,
                WeaponHoldStyle.TechBraced => _techBraced,
                _ => _oneHand,
            };
        }
    }
}
