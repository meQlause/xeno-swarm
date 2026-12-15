using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class TeamNoteView : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _label;

        public void Show(string text)
        {
            _label.text = text;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
