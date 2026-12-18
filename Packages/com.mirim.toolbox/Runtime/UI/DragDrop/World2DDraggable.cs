using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mirim.Toolbox.UI
{
    [RequireComponent(typeof(Collider2D))]
    public class World2DDraggable : MonoBehaviour
    {
        [SerializeField] private string m_payloadTag;
        [SerializeField] private bool m_returnWhenRejected = true;
        [SerializeField] private int m_draggingSortingBoost = 100;
        [SerializeField] private float m_returnDuration = 0.3f;
        [SerializeField] private AnimationCurve m_returnCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        public event Action<World2DDraggable> OnDragBegan;
        public event Action<World2DDraggable, World2DDropZone> OnAccepted;
        public event Action<World2DDraggable> OnRejected;
        public event Action<Vector3> OnMoved;

        public string PayloadTag => m_payloadTag;
        public bool ReturnWhenRejected { get => m_returnWhenRejected; set => m_returnWhenRejected = value; }
        public object Payload { get; set; }
        public bool Interactable { get; set; } = true;
        public World2DDropZone CurrentZone { get; set; }

        private readonly List<Renderer> m_renderers = new();
        private readonly List<int> m_originalSortingOrders = new();
        private Transform m_originParent;
        private Vector3 m_originPosition;
        private Vector3 m_grabOffset;
        private Coroutine m_returnCoroutine;

        private void Awake()
        {
            GetComponentsInChildren(true, m_renderers);
            for (int i = 0; i < m_renderers.Count; i++) m_originalSortingOrders.Add(m_renderers[i].sortingOrder);
        }

        public void BeginDrag(Vector3 p_pointerWorldPosition)
        {
            if (m_returnCoroutine != null)
            {
                StopCoroutine(m_returnCoroutine);
                m_returnCoroutine = null;
            }

            m_originParent = transform.parent;
            m_originPosition = transform.position;
            m_grabOffset = transform.position - p_pointerWorldPosition;

            for (int i = 0; i < m_renderers.Count; i++)
            {
                if (m_renderers[i] != null) m_renderers[i].sortingOrder = m_originalSortingOrders[i] + m_draggingSortingBoost;
            }

            OnDragBegan?.Invoke(this);
        }

        public void MoveTo(Vector3 p_pointerWorldPosition)
        {
            Vector3 l_target = p_pointerWorldPosition + m_grabOffset;
            l_target.z = m_originPosition.z;
            transform.position = l_target;

            OnMoved?.Invoke(l_target);
        }

        public void EndDrag(World2DDropZone p_zone)
        {
            RestoreSorting();

            if (p_zone != null)
            {
                CurrentZone = p_zone;
                OnAccepted?.Invoke(this, p_zone);
                return;
            }

            if (m_returnWhenRejected) ReturnToOrigin();
            OnRejected?.Invoke(this);
        }

        public void ReturnToOrigin()
        {
            if (m_originParent != null) transform.SetParent(m_originParent, true);

            if (m_returnCoroutine != null) StopCoroutine(m_returnCoroutine);
            m_returnCoroutine = StartCoroutine(AnimateReturnToOrigin());
        }

        private IEnumerator AnimateReturnToOrigin()
        {
            Vector3 l_start = transform.position;

            for (float l_time = 0f; l_time < m_returnDuration; l_time += Time.deltaTime)
            {
                transform.position = Vector3.LerpUnclamped(l_start, m_originPosition, m_returnCurve.Evaluate(l_time / m_returnDuration));
                yield return null;
            }

            transform.position = m_originPosition;
            m_returnCoroutine = null;
        }

        private void RestoreSorting()
        {
            for (int i = 0; i < m_renderers.Count; i++)
            {
                if (m_renderers[i] != null) m_renderers[i].sortingOrder = m_originalSortingOrders[i];
            }
        }
    }
}
