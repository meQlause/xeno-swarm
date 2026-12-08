using UnityEngine;

namespace ALS.Map
{
    public class PoweredDoor : MonoBehaviour
    {
        [SerializeField]
        private Generator _generator;

        [SerializeField]
        private Collider _body;

        [SerializeField]
        private GameObject _model;

        private void OnEnable()
        {
            _generator.Powered += Open;
        }

        private void OnDisable()
        {
            _generator.Powered -= Open;
        }

        private void Open()
        {
            _body.enabled = false;
            _model.SetActive(false);
        }
    }
}
