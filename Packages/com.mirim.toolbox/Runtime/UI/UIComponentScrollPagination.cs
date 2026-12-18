using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Mirim.Toolbox.UI
{
    public class UIComponentScrollPagination : MonoBehaviour
    {
        [SerializeField] private RectTransform m_viewport;
        [SerializeField] private RectTransform m_contentParent;
        [SerializeField] private int m_contentPerPage;
        [Tooltip("Can go outside 0-1 to overshoot the target page and settle back, for testing the feel of the movement.")]
        [SerializeField] private AnimationCurve m_pageAnimCurve;
        [SerializeField] private float m_pageAnimTime;

        [Header("Visibility")]
        [Tooltip("Only the items of the current page answer the mouse. The mask is wider than the viewport, so without this the sliver of a clipped item is still hoverable.")]
        [SerializeField] private bool m_blockOffPageItems = true;

        [Header("Sway")]
        [SerializeField] private float m_swayAngle;
        [SerializeField] private AnimationCurve m_swayCurve;

        private int m_currentPage;
        private int m_firstVisibleIndex;
        private Coroutine m_pageAnimCoroutine;
        private float m_swayDirection;

        private float l_pagePercent;
        private float l_swayRotation;

        public void OnResizeContentParent() => UpdateScroll();

        private void OnEnable() => StartCoroutine(ApplyPageInteractivityNextFrame());

        private void OnDisable()
        {
            if (m_swayAngle != 0f) SetItemsRotation(0f);
        }

        private IEnumerator ApplyPageInteractivityNextFrame()
        {
            yield return null;

            ApplyPageInteractivity();
        }

        private void ApplyPageInteractivity()
        {
            if (!m_blockOffPageItems || m_contentParent == null) return;

            int l_lastVisibleIndex = m_firstVisibleIndex + GetItemsPerPage() - 1;

            for (int i = 0; i < m_contentParent.childCount; i++)
            {
                RectTransform l_child = m_contentParent.GetChild(i) as RectTransform;
                if (l_child == null) continue;

                CanvasGroup l_group = l_child.GetComponent<CanvasGroup>();
                if (l_group == null) l_group = l_child.gameObject.AddComponent<CanvasGroup>();

                l_group.blocksRaycasts = i >= m_firstVisibleIndex && i <= l_lastVisibleIndex;
            }
        }

        public void RefreshPageInteractivity() 
        {
            ApplyPageInteractivity();
        }


        private float GetElementStep()
        {
            if (m_contentParent.childCount == 0) return 0f;

            if (m_contentParent.TryGetComponent(out GridLayoutGroup l_grid)) return l_grid.cellSize.x + l_grid.spacing.x;

            RectTransform l_firstChild = m_contentParent.GetChild(0).GetComponent<RectTransform>();
            float l_spacing = m_contentParent.GetComponent<HorizontalLayoutGroup>().spacing;
            return l_firstChild.rect.width + l_spacing;
        }

        private int GetRowCount()
        {
            if (!m_contentParent.TryGetComponent(out GridLayoutGroup l_grid)) return 1;

            return l_grid.constraint == GridLayoutGroup.Constraint.FixedRowCount ? Mathf.Max(1, l_grid.constraintCount) : 1;
        }

        private int GetColumnsPerPage() => Mathf.Max(1, m_contentPerPage / GetRowCount());

        private int GetItemsPerPage() => GetColumnsPerPage() * GetRowCount();

        public void UpdatePage(int p_page)
        {
            m_currentPage += p_page;

            int l_pageCount = Mathf.CeilToInt(m_contentParent.childCount / (float)GetItemsPerPage());
            m_currentPage = Mathf.Clamp(m_currentPage, 0, l_pageCount - 1);

            UpdateScroll();
        }

        [NaughtyAttributes.Button]
        public void UpdateScroll()
        {
            if (m_contentParent.childCount == 0) return;

            float l_elementStep = GetElementStep();
            int l_rowCount = GetRowCount();
            float l_maxScroll = Mathf.Min(0f, m_viewport.rect.width - m_contentParent.rect.width);
            float l_targetX = Mathf.Clamp(-m_currentPage * GetColumnsPerPage() * l_elementStep, l_maxScroll, 0f);

            m_firstVisibleIndex = l_elementStep > 0f ? Mathf.RoundToInt(-l_targetX / l_elementStep) * l_rowCount : 0;
            ApplyPageInteractivity();

            Vector2 l_newPosition = new Vector2(l_targetX, 0f);
            float l_delta = l_targetX - m_contentParent.anchoredPosition.x;
            m_swayDirection = Mathf.Approximately(l_delta, 0f) ? 0f : Mathf.Sign(l_delta);

            if (m_pageAnimCoroutine != null) StopCoroutine(m_pageAnimCoroutine);
            m_pageAnimCoroutine = StartCoroutine(UpdatePosAnim(l_newPosition));
        }

        private IEnumerator UpdatePosAnim(Vector2 p_nextPosition)
        {
            float l_time = 0f;
            Vector2 l_startPos = m_contentParent.anchoredPosition;

            while (l_time < m_pageAnimTime)
            {
                l_time += Time.deltaTime;
                l_pagePercent = m_pageAnimCurve.Evaluate(l_time / m_pageAnimTime);
                m_contentParent.anchoredPosition = Vector2.LerpUnclamped(l_startPos, p_nextPosition, l_pagePercent);

                if (m_swayAngle != 0f)
                {
                    l_swayRotation = m_swayDirection * m_swayAngle * m_swayCurve.Evaluate(l_time / m_pageAnimTime);
                    SetItemsRotation(l_swayRotation);
                }

                yield return null;
            }

            m_contentParent.anchoredPosition = p_nextPosition;
            if (m_swayAngle != 0f) SetItemsRotation(0f);
        }

        private void SetItemsRotation(float p_angle)
        {
            for (int i = 0; i < m_contentParent.childCount; i++)
            {
                m_contentParent.GetChild(i).localEulerAngles = new Vector3(0f, 0f, p_angle);
            }
        }
    }
}
