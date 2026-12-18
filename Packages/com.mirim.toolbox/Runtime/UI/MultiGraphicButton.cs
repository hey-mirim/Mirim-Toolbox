using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

namespace Mirim.Toolbox.UI
{
    public class MultiGraphicButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] bool m_updateColors = true;
        public Graphic[] m_additionalGraphics;
        [SerializeField] private Graphic[] m_ignoredHoverGraphics;
        [SerializeField] private Button m_button;
        [SerializeField] private UIAnimationBehaviour m_hoverAnimations;

        public bool IsHovered { get; private set; }
        public float m_leaveHoverTiming;

        public void OnPointerEnter(PointerEventData p_eventData)
        {
            if (m_button.interactable && !IsIgnoredGraphic(p_eventData.pointerEnter))
            {
                IsHovered = true;
                if (m_updateColors) UpdateGraphics(m_button.colors.highlightedColor);

                if (m_hoverAnimations != null
                    && !m_hoverAnimations.Animating
                    && m_hoverAnimations.CurrentState == UIAnimationType.LEAVE)
                {
                    m_hoverAnimations.PlayAnimations(UIAnimationType.ENTRY, () =>
                    {
                        if (IsHovered == false) StartCoroutine(WaitToHover(UIAnimationType.LEAVE));
                    });
                }
            }
        }

        IEnumerator WaitToHover(UIAnimationType p_hoverAnimType)
        {
            yield return new WaitForSeconds(m_leaveHoverTiming);
            m_hoverAnimations.PlayAnimations(p_hoverAnimType);
        }

        public void OnPointerExit(PointerEventData p_eventData)
        {
            if (m_button.interactable && !IsIgnoredGraphic(p_eventData.pointerEnter))
            {
                IsHovered = false;
                if (m_updateColors) UpdateGraphics(m_button.colors.normalColor);

                if (m_hoverAnimations != null
                    && !m_hoverAnimations.Animating
                    && m_hoverAnimations.CurrentState == UIAnimationType.ENTRY)
                {
                    m_hoverAnimations.PlayAnimations(UIAnimationType.LEAVE, () =>
                    {
                        if (IsHovered == true) StartCoroutine(WaitToHover(UIAnimationType.ENTRY));
                    });
                }
            }
        }

        public void OnPointerDown(PointerEventData p_eventData)
        {
            if (m_button.interactable && m_updateColors)
            {
                UpdateGraphics(m_button.colors.pressedColor);
            }
        }

        public void OnPointerUp(PointerEventData p_eventData)
        {
            if (m_button.interactable && m_updateColors)
            {
                UpdateGraphics(m_button.colors.highlightedColor);
            }
        }

        private void UpdateGraphics(Color p_color)
        {
            for (int i = 0; i < m_additionalGraphics.Length; i++)
            {
                m_additionalGraphics[i].color = p_color;
            }
        }

        private bool IsIgnoredGraphic(GameObject p_target)
        {
            if (p_target == null || m_ignoredHoverGraphics == null) return false;

            Graphic targetGraphic = p_target.GetComponent<Graphic>();
            if (targetGraphic != null)
            {
                return System.Array.Exists(m_ignoredHoverGraphics, g => g == targetGraphic);
            }
            return false;
        }
    }
}
