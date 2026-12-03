using UnityEngine;
using UnityEngine.EventSystems;

// Sits next to an OnScreenStick (ExactPositionWithDynamicOrigin) on the knob:
// the base jumps to where the thumb landed, the optional arrow points along the drag.
public class StickView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public RectTransform baseRect, arrow;
    public CanvasGroup baseGroup;
    bool held, fresh;

    public void OnPointerDown(PointerEventData e) { held = fresh = true; }
    public void OnPointerUp(PointerEventData e) { held = false; }

    void LateUpdate()
    {
        // OnScreenStick moves the knob to the touch point on press, so the knob is the origin on the first frame.
        if (!held || fresh) baseRect.position = transform.position;
        fresh = false;
        baseGroup.alpha = held ? 1 : 0.5f;
        if (!arrow) return;
        Vector2 d = baseRect.InverseTransformPoint(transform.position);
        arrow.gameObject.SetActive(held && d.sqrMagnitude > 400);
        arrow.localPosition = d.normalized * 140;
        arrow.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90);
    }
}
