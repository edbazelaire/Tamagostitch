using UnityEngine;
using UnityEngine.EventSystems;

namespace TamagoStitch
{
    /// <summary>
    /// Drag a world-space decoration sprite within the cake's local-space radius.
    /// Requires a Collider2D on this object and a Physics2DRaycaster on the camera
    /// so the EventSystem dispatches drag events.
    /// </summary>
    public class DecoDragger : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        // World-space mode (used by KitchenController)
        [HideInInspector] public Transform cakeTransform;
        [HideInInspector] public float maxLocalRadius = 0.5f;
        [HideInInspector] public Camera cam;

        // UI-space mode kept for older UI-based decoration flows.
        [HideInInspector] public RectTransform cakeRT;
        [HideInInspector] public float cakeRadius = 65f;

        private Vector3 _baseScale;
        private RectTransform _rt;
        private Canvas _canvas;

        private void Awake()
        {
            _baseScale = transform.localScale;
            _rt        = GetComponent<RectTransform>();
            _canvas    = GetComponentInParent<Canvas>();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_rt != null) _rt.SetAsLastSibling();
            transform.localScale = _baseScale * 1.2f;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (cakeTransform != null && cam != null)
            {
                Vector3 screen = new(eventData.position.x, eventData.position.y,
                                     Mathf.Abs(cam.transform.position.z - transform.position.z));
                Vector3 world = cam.ScreenToWorldPoint(screen);
                world.z = transform.position.z;
                transform.position = world;

                Vector3 local = transform.localPosition;
                if (local.magnitude > maxLocalRadius) local = local.normalized * maxLocalRadius;
                local.z = 0f;
                transform.localPosition = local;
                return;
            }

            if (cakeRT != null && _canvas != null && _rt != null)
            {
                Camera uiCam = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        cakeRT, eventData.position, uiCam, out Vector2 localPos))
                {
                    if (localPos.magnitude > cakeRadius) localPos = localPos.normalized * cakeRadius;
                    _rt.anchoredPosition = localPos;
                }
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            transform.localScale = _baseScale;
        }
    }
}
