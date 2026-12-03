using UnityEngine;

namespace ALS.UI
{
    public class SafeArea : MonoBehaviour
    {
        private Rect _last;

        private void Update()
        {
            var area = Screen.safeArea;
            if (area == _last)
            {
                return;
            }

            _last = area;
            var rect = (RectTransform)transform;
            var screen = new Vector2(Screen.width, Screen.height);
            rect.anchorMin = area.position / screen;
            rect.anchorMax = (area.position + area.size) / screen;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
