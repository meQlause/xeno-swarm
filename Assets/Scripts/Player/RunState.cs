using UnityEngine;

namespace ALS.Player
{
    public readonly struct RunState
    {
        public RunState(Vector3 localVelocity, bool isAiming, bool isBusy, bool isGrounded)
        {
            LocalVelocity = localVelocity;
            IsAiming = isAiming;
            IsBusy = isBusy;
            IsGrounded = isGrounded;
        }

        public Vector3 LocalVelocity { get; }

        public bool IsAiming { get; }

        public bool IsBusy { get; }

        public bool IsGrounded { get; }
    }
}
