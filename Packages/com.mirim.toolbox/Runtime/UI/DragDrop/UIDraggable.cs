using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Mirim.Toolbox.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class UIDraggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private string m_payloadTag;
        [SerializeField] private bool m_returnWhenRejected = true;
        [SerializeField] private float m_draggingAlpha = 0.7f;
        [SerializeField] private bool m_reparentToRootOnDrag = true;
        [SerializeField] private bool m_confineToParent = false;

        public static event Action<UIDraggable> OnAnyDragStarted;
        public static event Action<UIDraggable> OnAnyDragEnded;

        public event Action<UIDraggable, UIDropZone> OnAccepted;
        public event Action<UIDraggable> OnRejected;

        public string PayloadTag => m_payloadTag;
        public object Payload { get; set; }
        public UIDropZone CurrentZone { get; set; }
        public bool Interactable { get; set; } = true;
        public bool ReturnWhenRejected { get => m_returnWhenRejected; set => m_returnWhenRejected = value; }
        public bool ReparentToRootOnDrag { get => m_reparentToRootOnDrag; set => m_reparentToRootOnDrag = value; }
        public bool ConfineToParent { get => m_confineToParent; set => m_confineToParent = value; }

        private RectTransform m_rect;
        private CanvasGroup m_canvasGroup;
        private Canvas m_rootCanvas;
        private Transform m_originParent;
        private int m_originSibling;
        private Vector2 m_originAnchoredPosition;
        private bool m_accepted;
        private bool m_dragging;

        private void Awake()
        {
            m_rect = (RectTransform)transform;
            m_canvasGroup = GetComponent<CanvasGroup>();
        }

        public void OnBeginDrag(PointerEventData p_eventData)
        {
            if (!Interactable) return;

            if (m_rootCanvas == null)
            {
                Canvas l_canvas = GetComponentInParent<Canvas>();
                if (l_canvas != null) m_rootCanvas = l_canvas.rootCanvas;
            }

            m_dragging = true;
            m_accepted = false;
            m_originParent = m_rect.parent;
            m_originSibling = m_rect.GetSiblingIndex();
            m_originAnchoredPosition = m_rect.anchoredPosition;

            if (m_reparentToRootOnDrag && m_rootCanvas != null) m_rect.SetParent(m_rootCanvas.transform, true);
            m_rect.SetAsLastSibling();

            m_canvasGroup.blocksRaycasts = false;
            m_canvasGroup.alpha = m_draggingAlpha;

            OnAnyDragStarted?.Invoke(this);
        }

        public void OnDrag(PointerEventData p_eventData)
        {
            if (!m_dragging) return;

            float l_scale = m_rootCanvas != null ? m_rootCanvas.scaleFactor : 1f;
            Vector2 l_position = m_rect.anchoredPosition + p_eventData.delta / l_scale;

            if (m_confineToParent && m_rect.parent is RectTransform l_parentRect)
                l_position = ClampToParent(l_position, l_parentRect);

            m_rect.anchoredPosition = l_position;
        }

        private Vector2 ClampToParent(Vector2 p_position, RectTransform p_parent)
        {
            Rect l_parentRect = p_parent.rect;
            Vector2 l_halfSize = m_rect.rect.size * 0.5f;

            float l_x = Mathf.Clamp(p_position.x, l_parentRect.xMin + l_halfSize.x, l_parentRect.xMax - l_halfSize.x);
            float l_y = Mathf.Clamp(p_position.y, l_parentRect.yMin + l_halfSize.y, l_parentRect.yMax - l_halfSize.y);

            return new Vector2(l_x, l_y);
        }

        public void OnEndDrag(PointerEventData p_eventData)
        {
            if (!m_dragging) return;

            m_dragging = false;
            m_canvasGroup.blocksRaycasts = true;
            m_canvasGroup.alpha = 1f;

            if (m_accepted) return;

            if (m_returnWhenRejected) ReturnToOrigin();
            OnRejected?.Invoke(this);
            OnAnyDragEnded?.Invoke(this);
        }

        public void NotifyAccepted(UIDropZone p_zone)
        {
            m_accepted = true;
            CurrentZone = p_zone;
            OnAccepted?.Invoke(this, p_zone);
            OnAnyDragEnded?.Invoke(this);
        }

        public void ReturnToOrigin()
        {
            if (m_originParent == null) return;

            m_rect.SetParent(m_originParent, false);
            m_rect.SetSiblingIndex(m_originSibling);
            m_rect.anchoredPosition = m_originAnchoredPosition;
        }
    }
}
