using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace Mirim.Toolbox.UI
{
    public class BackgroundScrollEffect : MonoBehaviour
    {
        [Header("References")]
        [Required][SerializeField] private RawImage m_bgImage;

        [Header("Settings")]
        [SerializeField] private float m_scrollDistance = 0.5f;
        [SerializeField] private float m_animationDuration = 0.8f;

        [Tooltip("Reference aspect ratio m_scrollDistance was tuned for (e.g. 1.777 for 16:9).")]
        [SerializeField] private float m_referenceAspectRatio = 1.777f;

        [Header("Animation Control")]
        [SerializeField]
        private AnimationCurve m_moveCurve = new AnimationCurve(
                new Keyframe(0f, 0f, 0f, 1.5f),
                new Keyframe(0.45f, 1.08f, 0f, 0f),
                new Keyframe(0.75f, 0.99f, 0f, 0f),
                new Keyframe(1f, 1f, 0f, 0f)
            );

        private Vector2 m_startUvOffset;
        private Vector2 m_targetDirection;
        private Vector2 m_originalUvSize;
        private float m_aspectCorrection = 1f;
        private Coroutine m_moveRoutine;

        private void Awake()
        {
            m_originalUvSize = new Vector2(m_bgImage.uvRect.width, m_bgImage.uvRect.height);
        }

        private void OnDisable() => m_moveRoutine = null;

        private IEnumerator MoveRoutine()
        {
            float l_timer = 0f;
            float l_progress = 0f;

            while (l_progress < 1f)
            {
                l_timer += Time.deltaTime;
                l_progress = m_animationDuration > 0f ? Mathf.Clamp01(l_timer / m_animationDuration) : 1f;

                float l_curveValue = m_moveCurve.Evaluate(l_progress);
                float l_correctedDistance = m_scrollDistance * m_aspectCorrection;
                Vector2 l_currentOffset = m_startUvOffset + (m_targetDirection * (l_curveValue * l_correctedDistance));

                m_bgImage.uvRect = new Rect(l_currentOffset.x, l_currentOffset.y, m_originalUvSize.x, m_originalUvSize.y);

                yield return null;
            }

            m_moveRoutine = null;
        }

        public void TriggerMenuTransition(Vector2 p_direction)
        {
            float l_currentAspect = (float)Screen.width / Screen.height;

            m_aspectCorrection = m_referenceAspectRatio / l_currentAspect;

            if (Mathf.Abs(p_direction.y) > Mathf.Abs(p_direction.x))
            {
                m_aspectCorrection = 1f;            
            }

            m_targetDirection = p_direction.normalized;
            m_startUvOffset = m_bgImage.uvRect.position;

            if (m_moveRoutine != null) StopCoroutine(m_moveRoutine);
            m_moveRoutine = StartCoroutine(MoveRoutine());
        }

        [Button("Move Left")] public void MoveLeft() => TriggerMenuTransition(Vector2.left);
        [Button("Move Right")] public void MoveRight() => TriggerMenuTransition(Vector2.right);
        [Button("Move Up")] public void MoveUp() => TriggerMenuTransition(Vector2.up);
        [Button("Move Down")] public void MoveDown() => TriggerMenuTransition(Vector2.down);
    }
}
