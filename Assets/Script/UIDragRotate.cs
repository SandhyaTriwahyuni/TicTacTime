using UnityEngine;
using UnityEngine.EventSystems;

public class UIDragRotate : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    private RectTransform rectTransform;
    private Vector2 center;

    [Header("Referensi ClockManager")]
    public ClockManager clockManager;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform.parent as RectTransform,
            rectTransform.position,
            eventData.pressEventCamera,
            out center
        );
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform.parent as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out pos
        );

        Vector2 direction = pos - center;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        rectTransform.rotation = Quaternion.Euler(0, 0, angle);

        // Update digital clock text
        clockManager.UpdateTimeFromRotation();
    }
}
