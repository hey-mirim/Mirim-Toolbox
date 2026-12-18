using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mirim.Toolbox.Animation
{
    [ExecuteAlways]
    public class WorldLayout : MonoBehaviour
    {
        enum Align { Pivot, Center }

        [SerializeField, ReadOnly] List<Transform> m_activeChild = new List<Transform>();
        [SerializeField, ReadOnly] List<Vector3> m_childPosition = new List<Vector3>();
        [SerializeField] Align m_align;
        [SerializeField] Vector3 m_offset = new Vector3(0f, 1f, 0f);

        [SerializeField] bool m_sortingByActive = true;
        [SerializeField] bool m_reverse = false;
        [SerializeField] bool useAnim = false;
        [SerializeField] bool ignoreY = false;
        [SerializeField, ShowIf("useAnim")] float m_animDuration = 0;
        [SerializeField, ShowIf("useAnim")] AnimationCurve m_animCurve;

        Coroutine m_animCoroutine;
        int m_totalActive = 0;
        List<Vector3> m_childInitialPositionAnim = new List<Vector3>();
        Transform m_childToNotAnim;

        List<Transform> m_originalOrder = new List<Transform>();

        void Awake()
        {
            RefreshOriginalOrder();
        }

        [Button("Refresh Children")]
        public void RefreshOriginalOrder()
        {
            m_originalOrder.Clear();
            for (int i = 0; i < transform.childCount; i++)
                m_originalOrder.Add(transform.GetChild(i));
        }

        void SyncChildren()
        {
            for (int i = m_originalOrder.Count - 1; i >= 0; i--)
                if (m_originalOrder[i] == null || m_originalOrder[i].parent != transform) m_originalOrder.RemoveAt(i);

            for (int i = 0; i < transform.childCount; i++)
            {
                Transform l_child = transform.GetChild(i);
                if (!m_originalOrder.Contains(l_child)) m_originalOrder.Add(l_child);
            }
        }

        public void AddToLayout(Transform p_child)
        {
            if (!m_originalOrder.Contains(p_child))
                m_originalOrder.Add(p_child);
        }

        public void ReorganizeDontAnimThisChild(Transform p_child)
        {
            m_childToNotAnim = p_child;
            Reorganize();
        }

        [Button]
        public void Reorganize()
        {
            if (!gameObject.activeInHierarchy) return;

            SyncChildren();
            m_totalActive = GetTotalActive();

            if (m_totalActive > 0)
            {
                if (useAnim) m_childInitialPositionAnim.Clear();

                for (int i = 0; i < m_activeChild.Count; i++)
                {
                    if (m_sortingByActive) m_activeChild[i].SetSiblingIndex(i);
                    SetChildPosition(m_activeChild[i], i, m_reverse ? m_totalActive - 1 - i : i);

                    if (useAnim)
                    {
                        if (m_activeChild[i] != m_childToNotAnim) m_childInitialPositionAnim.Add(m_activeChild[i].localPosition);
                        else m_childInitialPositionAnim.Add(m_childPosition[i]);
                    }

                }

                if (useAnim)
                {
                    if (m_animCoroutine != null) StopCoroutine(m_animCoroutine);
                    if (gameObject.activeInHierarchy) m_animCoroutine = StartCoroutine(AnimReorder());
                }
            }
        }

        void SetChildPosition(Transform p_child, int p_index, int p_slot)
        {
            switch (m_align)
            {
                case Align.Pivot:
                    if (ignoreY) m_childPosition[p_index] = new Vector3(m_offset.x * p_slot, p_child.localPosition.y, m_offset.z * p_slot);
                    else m_childPosition[p_index] = (m_offset * p_slot);
                    break;
                case Align.Center:
                    if (ignoreY) m_childPosition[p_index] = new Vector3(-(((m_totalActive - 1) * m_offset.x) / 2f) + (m_offset.x * p_slot), p_child.localPosition.y, -(((m_totalActive - 1) * m_offset.z) / 2f) + (m_offset.z * p_slot));
                    else m_childPosition[p_index] = -(((m_totalActive - 1) * m_offset) / 2f) + (m_offset * p_slot);
                    break;
            }

            if (!useAnim)
            {
                p_child.localPosition = m_childPosition[p_index];
            }
        }

        IEnumerator AnimReorder()
        {
            for (float l_time = 0; l_time <= m_animDuration; l_time += Time.deltaTime)
            {
                for (int i = 0; i < m_activeChild.Count; i++)
                {
                    m_activeChild[i].localPosition = Vector3.LerpUnclamped(m_childInitialPositionAnim[i], m_childPosition[i], m_animCurve.Evaluate(l_time / m_animDuration));
                }
                yield return null;
            }

            for (int i = 0; i < m_activeChild.Count; i++)
            {
                m_activeChild[i].localPosition = m_childPosition[i];
            }
        }

        int GetTotalActive()
        {
            m_activeChild.Clear();
            m_childPosition.Clear();

            for (int i = 0; i < m_originalOrder.Count; i++)
            {
                if (m_originalOrder[i] == null) continue;
                if (!m_originalOrder[i].gameObject.activeInHierarchy) continue;

                m_activeChild.Add(m_originalOrder[i]);
                m_childPosition.Add(Vector3.zero);
            }

            return m_activeChild.Count;
        }
    }
}