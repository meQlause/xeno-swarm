using UnityEngine;

namespace ALS.Map
{
    public class LockedCache : MonoBehaviour
    {
        [SerializeField]
        private Breakable _lock;

        [SerializeField]
        private GameObject _closed;

        [SerializeField]
        private GameObject _open;

        private void Awake()
        {
            _lock.Finished += _ => Open();
        }

        private void Open()
        {
            _closed.SetActive(false);
            _open.SetActive(true);
        }
    }
}
