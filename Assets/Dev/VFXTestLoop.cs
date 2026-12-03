using UnityEngine;

namespace ALS.Dev
{
    public class VFXTestLoop : MonoBehaviour
    {
        [SerializeField]
        private float _interval = 4f;

        private float _nextTime;

        private void Update()
        {
            if (Time.time < _nextTime)
            {
                return;
            }

            _nextTime = Time.time + _interval;
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(false);
                child.gameObject.SetActive(true);
                foreach (ParticleSystem system in child.GetComponentsInChildren<ParticleSystem>(true))
                {
                    system.Play(true);
                }
            }
        }
    }
}
