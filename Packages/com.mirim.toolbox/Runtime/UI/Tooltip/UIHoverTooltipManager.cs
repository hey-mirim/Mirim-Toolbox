using System;
using System.Collections;
using Mirim.Toolbox.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Mirim.Toolbox.UI
{
    public class UIHoverTooltipManager : Singleton<UIHoverTooltipManager>
    {
        [Header("References")]
        [SerializeField] private RectTransform m_tooltipContainer;        
        [SerializeField] private TextMeshProUGUI m_tooltipText;
        [SerializeField] private UIAnimationBehaviour m_animation;
        [SerializeField] private Image m_iconImage;

        [Header("Size")]
        [SerializeField] private float m_maxTextWidth;
        [SerializeField] private RectOffset m_padding;
        [SerializeField] private float m_iconHeight;
        [SerializeField] private float m_iconSpacing;

        [Header("Settings")]
        [SerializeField] private Vector2 m_offset = new Vector2(20, 20);
        [SerializeField] private bool m_clampToScreen = true;

        private Canvas m_mainCanvas;
        private Coroutine m_followRoutine;

        public event Action OnTooltipShown;
        public event Action OnTooltipHidden;

        protected override void OnAwake()
        {
            m_mainCanvas = GetComponentInParent<Canvas>();
            HideTooltip();
        }

        private IEnumerator FollowMouseRoutine()
        {
            while (m_tooltipContainer.gameObject.activeSelf)
            {
                FollowMouse();
                yield return null;
            }

            m_followRoutine = null;
        }

        public void ShowTooltip(string p_text, Sprite p_icon = null)
        {
            OnTooltipShown?.Invoke();

            m_tooltipText.text = p_text;
            m_tooltipContainer.gameObject.SetActive(true);

            if (m_iconImage != null)
            {
                m_iconImage.sprite = p_icon;
                m_iconImage.gameObject.SetActive(p_icon != null);
            }

            FitToText(p_text, p_icon);

            LayoutRebuilder.ForceRebuildLayoutImmediate(m_tooltipContainer);

            FollowMouse();
            if (isActiveAndEnabled) m_followRoutine ??= StartCoroutine(FollowMouseRoutine());

            if (m_animation != null)
                m_animation.PlayAnimations(UIAnimationType.ENTRY);
        }

        public void HideTooltip()
        {
            OnTooltipHidden?.Invoke();

            if (m_animation != null)
            {
                m_animation.PlayAnimations(UIAnimationType.LEAVE, () => m_tooltipContainer.gameObject.SetActive(false));
            }
            else
            {
                m_tooltipContainer.gameObject.SetActive(false);
            }
        }

        private void FitToText(string p_text, Sprite p_icon)
        {
            if (m_maxTextWidth <= 0) return;

            Vector2 l_textSize = m_tooltipText.GetPreferredValues(p_text, m_maxTextWidth, 0);
            l_textSize.x = Mathf.Min(l_textSize.x, m_maxTextWidth);

            float l_headerHeight = 0;
            Vector2 l_contentSize = l_textSize;

            if (p_icon != null && m_iconImage != null)
            {
                Vector2 l_iconSize = new Vector2(m_iconHeight * p_icon.rect.width / p_icon.rect.height, m_iconHeight);
                m_iconImage.rectTransform.sizeDelta = l_iconSize;
                m_iconImage.rectTransform.anchoredPosition = new Vector2((m_padding.left - m_padding.right) * 0.5f, -m_padding.top);

                l_headerHeight = m_iconHeight + m_iconSpacing;
                l_contentSize.x = Mathf.Max(l_contentSize.x, l_iconSize.x);
                l_contentSize.y += l_headerHeight;
            }

            m_tooltipText.rectTransform.sizeDelta = l_textSize;
            m_tooltipText.rectTransform.anchoredPosition = new Vector2((m_padding.left - m_padding.right) * 0.5f, (m_padding.bottom - m_padding.top - l_headerHeight) * 0.5f);
            m_tooltipContainer.sizeDelta = l_contentSize + new Vector2(m_padding.horizontal, m_padding.vertical);
        }

        private void FollowMouse()
        {
            if (Mouse.current == null) return;

            Vector2 l_mousePosition = Mouse.current.position.ReadValue();

            Vector2 l_localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)transform,
                l_mousePosition,
                m_mainCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : m_mainCanvas.worldCamera,
                out l_localPoint
            );

            Vector2 l_finalPos = l_localPoint + m_offset;

            if (m_clampToScreen)
            {
                l_finalPos = ClampToCanvas(l_finalPos);          
            }

            m_tooltipContainer.anchoredPosition = l_finalPos;
        }

        private void OnDisable() => m_followRoutine = null;

        private Vector2 ClampToCanvas(Vector2 p_pos)
        {
            Rect l_canvasRect = ((RectTransform)transform).rect;
            Rect l_tooltipRect = m_tooltipContainer.rect;

            float l_minX = l_canvasRect.xMin + (l_tooltipRect.width * m_tooltipContainer.pivot.x);
            float l_maxX = l_canvasRect.xMax - (l_tooltipRect.width * (1 - m_tooltipContainer.pivot.x));
            float l_minY = l_canvasRect.yMin + (l_tooltipRect.height * m_tooltipContainer.pivot.y);
            float l_maxY = l_canvasRect.yMax - (l_tooltipRect.height * (1 - m_tooltipContainer.pivot.y));

            p_pos.x = Mathf.Clamp(p_pos.x, l_minX, l_maxX);
            p_pos.y = Mathf.Clamp(p_pos.y, l_minY, l_maxY);

            return p_pos;
        }
    }
}
