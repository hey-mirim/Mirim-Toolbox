using UnityEngine;
using UnityEngine.EventSystems;

namespace Mirim.Toolbox.UI
{
    public class UIHoverTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Content")]
        [TextArea(3, 10)]
        [SerializeField] private string m_tooltipContent;

        private Sprite m_icon;

        public void SetContent(string p_content, Sprite p_icon = null)
        {
            m_tooltipContent = p_content;
            m_icon = p_icon;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (UIHoverTooltipManager.Instance != null)
            {
                UIHoverTooltipManager.Instance.ShowTooltip(m_tooltipContent, m_icon);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (UIHoverTooltipManager.Instance != null)
            {
                UIHoverTooltipManager.Instance.HideTooltip();
            }
        }

        private void OnDisable()
        {
            if (UIHoverTooltipManager.Instance != null)
            {
                UIHoverTooltipManager.Instance.HideTooltip();
            }
        }
    }
}
