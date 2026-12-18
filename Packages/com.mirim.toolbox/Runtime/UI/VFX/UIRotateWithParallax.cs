using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace Mirim.Toolbox.UI
{
    public class UIRotateWithParallax : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler, IPointerExitHandler
    {
        [System.Serializable]
        public class ParallaxLayer
        {
            public RectTransform transform;
            [Range(-50f, 50f)] public float intensity;
            [HideInInspector] public Vector2 initialPosition;
        }

        private const float k_settleThreshold = 0.01f;

        [Header("Rotation Settings")]
        [FormerlySerializedAs("cardContainer")][SerializeField] private RectTransform m_cardContainer;
        [FormerlySerializedAs("maxRotation")][SerializeField] private float m_maxRotation = 15f;
        [FormerlySerializedAs("smoothSpeed")][SerializeField] private float m_smoothSpeed = 10f;

        [Header("Followers (No Hierarchy)")]
        [Tooltip("Objects that copy this card's rotation.")]
        [FormerlySerializedAs("rotationFollowers")][SerializeField] private List<Transform> m_rotationFollowers = new();

        [Header("Parallax Layers")]
        [FormerlySerializedAs("layers")][SerializeField] private List<ParallaxLayer> m_layers = new();

        private Vector2 m_inputOffset;
        private Quaternion m_targetRotation = Quaternion.identity;
        private bool m_isHovering;
        private Coroutine m_animateRoutine;

        private void Start()
        {
            foreach (ParallaxLayer l_layer in m_layers)
            {
                if (l_layer.transform != null) l_layer.initialPosition = l_layer.transform.anchoredPosition;
            }
        }

        private void OnDisable()
        {
            m_animateRoutine = null;
            ResetInput();
        }

        public void OnPointerEnter(PointerEventData p_eventData)
        {
            m_isHovering = true;
            StartAnimating();
        }

        public void OnPointerMove(PointerEventData p_eventData)
        {
            if (!m_isHovering || m_cardContainer == null) return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(m_cardContainer, p_eventData.position, p_eventData.enterEventCamera, out Vector2 l_localPoint))
                return;

            Vector2 l_halfSize = m_cardContainer.rect.size * 0.5f;

            m_inputOffset = new Vector2(Mathf.Clamp(l_localPoint.x / l_halfSize.x, -1f, 1f), Mathf.Clamp(l_localPoint.y / l_halfSize.y, -1f, 1f));
            m_targetRotation = Quaternion.Euler(m_inputOffset.y * m_maxRotation, -m_inputOffset.x * m_maxRotation, 0);
        }

        public void OnPointerExit(PointerEventData p_eventData)
        {
            ResetInput();
            StartAnimating();
        }

        private void ResetInput()
        {
            m_isHovering = false;
            m_inputOffset = Vector2.zero;
            m_targetRotation = Quaternion.identity;
        }

        private void StartAnimating()
        {
            if (isActiveAndEnabled) m_animateRoutine ??= StartCoroutine(AnimateRoutine());
        }

        private IEnumerator AnimateRoutine()
        {
            bool l_settled = false;

            while (m_isHovering || !l_settled)
            {
                float l_step = Time.deltaTime * m_smoothSpeed;
                l_settled = ApplyRotation(l_step) & ApplyParallax(l_step);
                yield return null;
            }

            m_animateRoutine = null;
        }

        private bool ApplyRotation(float p_step)
        {
            if (m_cardContainer == null) return true;

            m_cardContainer.localRotation = Quaternion.Slerp(m_cardContainer.localRotation, m_targetRotation, p_step);

            foreach (Transform l_follower in m_rotationFollowers)
            {
                if (l_follower != null) l_follower.localRotation = m_cardContainer.localRotation;
            }

            return Quaternion.Angle(m_cardContainer.localRotation, m_targetRotation) < k_settleThreshold;
        }

        private bool ApplyParallax(float p_step)
        {
            bool l_settled = true;

            foreach (ParallaxLayer l_layer in m_layers)
            {
                if (l_layer.transform == null) continue;

                Vector2 l_targetPosition = l_layer.initialPosition + (m_inputOffset * l_layer.intensity);
                l_layer.transform.anchoredPosition = Vector2.Lerp(l_layer.transform.anchoredPosition, l_targetPosition, p_step);

                if ((l_layer.transform.anchoredPosition - l_targetPosition).sqrMagnitude > k_settleThreshold * k_settleThreshold) l_settled = false;
            }

            return l_settled;
        }
    }
}
