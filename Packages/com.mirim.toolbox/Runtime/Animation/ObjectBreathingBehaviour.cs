using System.Collections;
using UnityEngine;

namespace Mirim.Toolbox.Animation
{
    public class ObjectBreathingBehaviour : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform m_targetTransform;

        [Header("Breathing")]
        [SerializeField] private float m_breathsPerSecond = 0.5f;
        [SerializeField] private float m_squashAmount = 0.04f;

        [Header("Sway")]
        [SerializeField] private float m_swaysPerSecond = 0.3f;
        [SerializeField] private float m_swayAngle = 2f;

        [Header("Playback")]
        [SerializeField] private bool m_playOnEnable = true;
        [SerializeField] private bool m_useUnscaledTime;

        [Header("Playback")]
        [SerializeField] private float m_stopingDuration = 0.3f;
        [SerializeField] private AnimationCurve m_stopingCurve;

        private Coroutine m_routine;
        private Vector3 m_baseScale;
        private Vector3 m_baseAngles;
        private Vector3 m_scale;
        private Vector3 m_angles;
        private bool m_baseCaptured;

        bool l_stoping = false;
        float m_time;

        private void OnEnable()
        {
            if (m_playOnEnable) Play();
        }

        private void OnDisable()
        {
            Stop(true);
        }

        public void Play()
        {
            if (m_targetTransform == null) return;

            m_baseScale = m_targetTransform.localScale;
            m_baseAngles = m_targetTransform.localEulerAngles;
            m_baseCaptured = true;

            l_stoping = false;
            l_timeStoping = 0;
            l_timeToStop = 0;

            if (m_routine != null) StopCoroutine(m_routine);
            m_routine = StartCoroutine(BreathingRoutine());
        }

        public void Stop(bool p_immediately = false)
        {
            if(p_immediately)
            {
                if (m_routine != null) StopCoroutine(m_routine);
                l_stoping = false;
                l_timeStoping = 0;
                l_timeToStop = 0;
            }

            if (m_routine != null)
            {
                l_stoping = true;
                l_timeToStop = m_time;
                l_timeStoping = l_timeToStop;
            }

            if (!m_baseCaptured || m_targetTransform == null) return;
        }

        float l_timeToStop, l_timeStoping;
        private IEnumerator BreathingRoutine()
        {
            m_scale = m_baseScale;
            m_angles = m_baseAngles;

            while (true)
            {
                m_time += (m_useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
                l_timeStoping = l_stoping ? l_timeStoping + (m_stopingCurve.Evaluate((m_time - l_timeToStop) / m_stopingDuration) * Time.deltaTime) : m_time;
                float l_breath = Mathf.Sin(l_timeStoping * m_breathsPerSecond * 2f * Mathf.PI) * m_squashAmount;

                m_scale.x = m_baseScale.x * (1f - l_breath);
                m_scale.y = m_baseScale.y * (1f + l_breath);
                m_targetTransform.localScale = m_scale;

                m_angles.z = m_baseAngles.z + Mathf.Sin(l_timeStoping * m_swaysPerSecond * 2f * Mathf.PI) * m_swayAngle;
                m_targetTransform.localEulerAngles = m_angles;

                if (l_stoping
                    && m_time - l_timeToStop > m_stopingDuration)
                {
                    StopCoroutine(m_routine);
                    yield break;
                }

                yield return null;
            }
        }
    }
}
