using UnityEngine;

// Fits this rect to Screen.safeArea (notches, rounded corners).
public class SafeArea : MonoBehaviour
{
    Rect last;

    void Update()
    {
        var r = Screen.safeArea;
        if (r == last) return;
        last = r;
        var rt = (RectTransform)transform;
        var s = new Vector2(Screen.width, Screen.height);
        rt.anchorMin = r.position / s;
        rt.anchorMax = (r.position + r.size) / s;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
