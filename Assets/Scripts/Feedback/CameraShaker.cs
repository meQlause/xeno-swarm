using Unity.Cinemachine;
using UnityEngine;

namespace ALS.Feedback
{
    public class CameraShaker : MonoBehaviour
    {
        [SerializeField]
        private CinemachineImpulseSource _source;

        public void Bind(FeedbackData data)
        {
            _source.ImpulseDefinition.ImpulseDuration = data.ShakeSeconds;
        }

        public void Shake(float strength)
        {
            _source.GenerateImpulseWithForce(strength);
        }
    }
}
