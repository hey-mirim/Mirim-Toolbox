using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Mirim.Toolbox.UI
{
    public class UIDropZone : MonoBehaviour, IDropHandler
    {
        [SerializeField] private RectTransform m_contentParent;
        [SerializeField] private int m_capacity = -1;
        [SerializeField] private string[] m_acceptedTags;
        [SerializeField] private GameObject m_compatibleHighlight;
        [SerializeField] private bool m_reparentOnAccept = true;

        public event Action<UIDraggable> OnAccepted;
        public event Action<UIDraggable> OnRejected;

        public Func<UIDraggable, bool> AcceptFilter;

        private readonly List<UIDraggable> m_items = new();

        public int Count => m_items.Count;
        public bool IsFull => m_capacity >= 0 && m_items.Count >= m_capacity;
        public RectTransform ContentParent => m_contentParent;

        private void Awake()
        {
            if (m_contentParent == null) m_contentParent = (RectTransform)transform;
            SetHighlight(false);
        }

        private void OnEnable()
        {
            UIDraggable.OnAnyDragStarted += HandleOnAnyDragStarted;
            UIDraggable.OnAnyDragEnded += HandleOnAnyDragEnded;
        }

        private void OnDisable()
        {
            UIDraggable.OnAnyDragStarted -= HandleOnAnyDragStarted;
            UIDraggable.OnAnyDragEnded -= HandleOnAnyDragEnded;
            SetHighlight(false);
        }

        public bool CanAccept(UIDraggable p_draggable)
        {
            if (p_draggable == null || IsFull) return false;
            if (m_items.Contains(p_draggable)) return false;

            if (m_acceptedTags != null && m_acceptedTags.Length > 0)
            {
                bool l_tagMatched = false;
                for (int i = 0; i < m_acceptedTags.Length; i++)
                {
                    if (m_acceptedTags[i] != p_draggable.PayloadTag) continue;
                    l_tagMatched = true;
                    break;
                }

                if (!l_tagMatched) return false;
            }

            return AcceptFilter == null || AcceptFilter(p_draggable);
        }

        public void OnDrop(PointerEventData p_eventData)
        {
            UIDraggable l_draggable = p_eventData.pointerDrag != null
                ? p_eventData.pointerDrag.GetComponent<UIDraggable>()
                : null;

            if (l_draggable == null) return;

            if (!CanAccept(l_draggable))
            {
                OnRejected?.Invoke(l_draggable);
                return;
            }

            Adopt(l_draggable);
        }

        public void Adopt(UIDraggable p_draggable)
        {
            if (p_draggable.CurrentZone != null && p_draggable.CurrentZone != this)
                p_draggable.CurrentZone.Release(p_draggable);

            m_items.Add(p_draggable);

            if (m_reparentOnAccept)
            {
                p_draggable.transform.SetParent(m_contentParent, false);
                p_draggable.transform.SetAsLastSibling();
            }

            p_draggable.NotifyAccepted(this);
            OnAccepted?.Invoke(p_draggable);
        }

        public void Release(UIDraggable p_draggable)
        {
            if (!m_items.Remove(p_draggable)) return;
            if (p_draggable.CurrentZone == this) p_draggable.CurrentZone = null;
        }

        public void ReleaseAll()
        {
            for (int i = m_items.Count - 1; i >= 0; i--)
            {
                if (m_items[i] != null && m_items[i].CurrentZone == this) m_items[i].CurrentZone = null;
            }

            m_items.Clear();
        }

        private void HandleOnAnyDragStarted(UIDraggable p_draggable) => SetHighlight(CanAccept(p_draggable));

        private void HandleOnAnyDragEnded(UIDraggable p_draggable) => SetHighlight(false);

        private void SetHighlight(bool p_visible)
        {
            if (m_compatibleHighlight != null) m_compatibleHighlight.SetActive(p_visible);
        }
    }
}
