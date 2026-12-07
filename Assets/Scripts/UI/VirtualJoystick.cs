using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform handle;
    [SerializeField] private float radius = 65f;
    [SerializeField] private PlayerController2D player;
    private RectTransform root;

    private void Awake() => root = transform as RectTransform;

    public void SetPlayer(PlayerController2D value) => player = value;

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        if (root == null || handle == null || player == null) return;
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root, eventData.position, eventData.pressEventCamera, out localPoint)) return;
        Vector2 direction = Vector2.ClampMagnitude(localPoint / Mathf.Max(1f, radius), 1f);
        handle.anchoredPosition = direction * radius;
        player.SetMoveInput(direction.x);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (handle != null) handle.anchoredPosition = Vector2.zero;
        if (player != null) player.SetMoveInput(0f);
    }
}