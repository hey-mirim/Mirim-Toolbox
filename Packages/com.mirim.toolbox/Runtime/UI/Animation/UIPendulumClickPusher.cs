using UnityEngine;
using UnityEngine.EventSystems;

namespace Mirim.Toolbox.UI
{
    [RequireComponent(typeof(RectTransform))]
    public class UIPendulumClickPusher : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private UIPendulumBehaviour m_pendulum;
        [SerializeField] private RectTransform m_clickArea;
        [SerializeField] private bool m_invertDirection;

        private void Awake()
        {
            if (m_clickArea == null) m_clickArea = transform as RectTransform;
        }

        public void OnPointerClick(PointerEventData p_eventData)
        {
            if (m_pendulum == null || m_clickArea == null) return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_clickArea, p_eventData.position, p_eventData.pressEventCamera, out Vector2 l_local);
            bool l_clickedRight = l_local.x > m_clickArea.rect.center.x;

            int l_direction = l_clickedRight ? 1 : -1;
            if (m_invertDirection) l_direction = -l_direction;

            m_pendulum.Push(l_direction);
        }
    }
}
