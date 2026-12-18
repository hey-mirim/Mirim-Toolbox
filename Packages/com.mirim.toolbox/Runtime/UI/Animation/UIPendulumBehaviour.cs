using System;
using System.Collections;
using NaughtyAttributes;
using UnityEngine;

namespace Mirim.Toolbox.UI
{
    public class UIPendulumBehaviour : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private RectTransform m_targetRect;

        [Header("Pendulum")]
        [SerializeField] private float m_maxAngle = 20f;
        [SerializeField] private float m_duration = 1f;
        [SerializeField][Min(1)] private int m_swings = 4;
        [SerializeField][Min(0.1f)] private float m_damping = 4f;

        [Header("Playback")]
        [SerializeField] private bool m_playOnEnable;
        [SerializeField] private bool m_useUnscaledTime;

        private Coroutine m_routine;
        private float m_baseZ;
        private bool m_baseCaptured;
        private int m_pushDir = -1;

        private void Awake()
        {
            if (m_targetRect == null) m_targetRect = GetComponent<RectTransform>();
            CaptureBase();
        }

        private void OnEnable()
        {
            if (m_playOnEnable) Play();
        }

        private void OnDisable()
        {
            Stop();
        }

        public void CaptureBase()
        {
            if (m_targetRect == null) return;
            m_baseZ = m_targetRect.localEulerAngles.z;
            m_baseCaptured = true;
        }

        public bool IsPlaying => m_routine != null;

        public void Play() => Play(null);

        public void Play(Action p_onComplete)
        {
            if (m_routine != null) return;

            if (m_targetRect == null || m_duration <= 0f)
            {
                p_onComplete?.Invoke();
                return;
            }

            m_routine = StartCoroutine(PendulumRoutine(p_onComplete));
        }

        public void Push() => Push(null);

        public void Push(Action p_onComplete)
        {
            m_pushDir = -m_pushDir;
            PushInternal(m_pushDir, p_onComplete);
        }

        public void Push(int p_direction) => Push(p_direction, null);

        public void Push(int p_direction, Action p_onComplete)
        {
            PushInternal(p_direction >= 0 ? 1 : -1, p_onComplete);
        }

        private void PushInternal(int p_direction, Action p_onComplete)
        {
            if (m_targetRect == null || m_duration <= 0f)
            {
                p_onComplete?.Invoke();
                return;
            }

            if (!m_baseCaptured) CaptureBase();

            float l_currentOffset = m_routine != null ? Mathf.DeltaAngle(m_baseZ, m_targetRect.localEulerAngles.z) : 0f;

            if (m_routine != null) StopCoroutine(m_routine);
            m_routine = StartCoroutine(PendulumRoutine(p_onComplete, l_currentOffset, p_direction));
        }

        public void Stop()
        {
            if (m_routine != null)
            {
                StopCoroutine(m_routine);
                m_routine = null;
            }

            if (m_baseCaptured) ApplyZ(0f);
        }

        private IEnumerator PendulumRoutine(Action p_onComplete, float p_startOffset = 0f, int p_direction = 1)
        {
            if (!m_baseCaptured) CaptureBase();

            float l_elapsed = 0f;
            float l_endDecay = Mathf.Exp(-m_damping);
            float l_norm = 1f - l_endDecay;

            while (l_elapsed < m_duration)
            {
                float l_u = l_elapsed / m_duration;
                float l_decay = (Mathf.Exp(-m_damping * l_u) - l_endDecay) / l_norm;
                float l_mainSwing = p_direction * m_maxAngle * Mathf.Sin(l_u * m_swings * Mathf.PI);
                float l_offsetFade = Mathf.Exp(-l_u * m_damping * 3f);
                float l_angle = l_decay * l_mainSwing + p_startOffset * l_offsetFade;

                ApplyZ(l_angle);

                l_elapsed += m_useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
                yield return null;
            }

            ApplyZ(0f);
            m_routine = null;
            p_onComplete?.Invoke();
        }

        private void ApplyZ(float p_offset)
        {
            Vector3 l_euler = m_targetRect.localEulerAngles;
            m_targetRect.localEulerAngles = new Vector3(l_euler.x, l_euler.y, m_baseZ + p_offset);
        }

#if UNITY_EDITOR
        [Button("Play (Play Mode)")]
        private void DebugPlay()
        {
            if (Application.isPlaying) Play();
        }

        [Button("Push (Play Mode)")]
        private void DebugPush()
        {
            if (Application.isPlaying) Push();
        }
#endif
    }
}
