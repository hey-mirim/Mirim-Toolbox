using System;
using System.Collections.Generic;
using UnityEngine;

namespace Mirim.Toolbox.UI
{
    [RequireComponent(typeof(Collider2D))]
    public class World2DDropZone : MonoBehaviour
    {
        [SerializeField] private Transform m_contentParent;
        [SerializeField] private int m_capacity = -1;
        [SerializeField] private string[] m_acceptedTags;
        [SerializeField] private GameObject m_compatibleHighlight;
        [SerializeField] private bool m_reparentOnAccept;

        public event Action<World2DDraggable> OnAccepted;
        public event Action<World2DDraggable> OnRejected;

        public Func<World2DDraggable, bool> AcceptFilter;

        private static readonly HashSet<World2DDropZone> m_allZones = new();

        private readonly List<World2DDraggable> m_items = new();

        internal static IReadOnlyCollection<World2DDropZone> AllZones => m_allZones;

        public int Count => m_items.Count;
        public bool IsFull => m_capacity >= 0 && m_items.Count >= m_capacity;
        public Transform ContentParent => m_contentParent != null ? m_contentParent : transform;

        private void Awake()
        {
            m_allZones.Add(this);
            SetHighlight(false);
        }

        private void OnDestroy() => m_allZones.Remove(this);

        private void OnEnable()
        {
            World2DDragManager.OnAnyDragStarted += HandleOnAnyDragStarted;
            World2DDragManager.OnAnyDragEnded += HandleOnAnyDragEnded;
        }

        private void OnDisable()
        {
            World2DDragManager.OnAnyDragStarted -= HandleOnAnyDragStarted;
            World2DDragManager.OnAnyDragEnded -= HandleOnAnyDragEnded;
            SetHighlight(false);
        }

        public bool CanAccept(World2DDraggable p_draggable)
        {
            if (p_draggable == null) return false;

            if (IsFull)
            {
                if (World2DDragManager.VerboseLogs) Debug.Log($"[World2DDropZone] {name} rejected {p_draggable.name}: zone is full ({m_items.Count}/{m_capacity}).");
                return false;
            }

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

                if (!l_tagMatched)
                {
                    if (World2DDragManager.VerboseLogs) Debug.Log($"[World2DDropZone] {name} rejected {p_draggable.name}: PayloadTag '{p_draggable.PayloadTag}' not in accepted tags.");
                    return false;
                }
            }

            if (AcceptFilter != null && !AcceptFilter(p_draggable))
            {
                if (World2DDragManager.VerboseLogs) Debug.Log($"[World2DDropZone] {name} rejected {p_draggable.name}: AcceptFilter returned false.");
                return false;
            }

            return true;
        }

        public void Adopt(World2DDraggable p_draggable)
        {
            if (p_draggable.CurrentZone != null && p_draggable.CurrentZone != this)
                p_draggable.CurrentZone.Release(p_draggable);

            m_items.Add(p_draggable);

            if (m_reparentOnAccept) p_draggable.transform.SetParent(ContentParent, true);

            if (OnAccepted == null)
                Debug.LogWarning($"[World2DDropZone] {name} accepted {p_draggable.name} but has zero OnAccepted subscribers - nothing will react to this drop. Check that the listener references this exact GameObject.");

            OnAccepted?.Invoke(p_draggable);
        }

        public void Release(World2DDraggable p_draggable)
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

        public void NotifyRejected(World2DDraggable p_draggable) => OnRejected?.Invoke(p_draggable);

        private void HandleOnAnyDragStarted(World2DDraggable p_draggable) => SetHighlight(CanAccept(p_draggable));

        private void HandleOnAnyDragEnded(World2DDraggable p_draggable) => SetHighlight(false);

        private void SetHighlight(bool p_visible)
        {
            if (m_compatibleHighlight != null) m_compatibleHighlight.SetActive(p_visible);
        }
    }
}
