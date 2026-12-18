using System.Collections;
using UnityEngine;

namespace Mirim.Toolbox.UI
{
    public class UIIdleSway : MonoBehaviour
    {
        [SerializeField] private RectTransform m_target;

        [Header("Idle")]
        [SerializeField] private float m_swayAngle;
        [SerializeField] private float m_swaysPerSecond;
        [SerializeField] private float m_pulseAmount;
        [SerializeField] private float m_pulsesPerSecond;

        [Header("Kick")]
        [SerializeField] private float m_kickAngle;
        [SerializeField] private float m_kicksPerSecond;
        [SerializeField] private float m_kickDamping;

        [Header("Inertia")]
        [SerializeField] private float m_inertiaPerSpeed;
        [SerializeField] private float m_inertiaMaxAngle;
        [SerializeField] private float m_inertiaStiffness;
        [SerializeField] private float m_inertiaDamping;

        private Coroutine m_swayRoutine;
        private Vector3 m_baseScale;
        private Vector3 m_baseAngles;
        private float m_phase;
        private float m_kickTime;
        private float m_kickAmplitude;
        private float l_time;
        private float l_angle;
        private float l_pulse;
        private Vector3 l_angles;
        private Vector3 l_lastPosition;
        private float l_deltaTime;
        private float l_speed;
        private float l_inertiaTarget;
        private float l_inertiaAngle;
        private float l_inertiaVelocity;

        private void Awake()
        {
            m_baseScale = m_target.localScale;
            m_baseAngles = m_target.localEulerAngles;
            m_phase = Random.value * 10f;
        }

        private void OnEnable()
        {
            m_kickAmplitude = 0f;
            l_lastPosition = m_target.position;
            l_inertiaAngle = 0f;
            l_inertiaVelocity = 0f;
            m_swayRoutine = StartCoroutine(SwayRoutine());
        }

        private void OnDisable()
        {
            if (m_swayRoutine != null) StopCoroutine(m_swayRoutine);
            m_swayRoutine = null;
            m_target.localScale = m_baseScale;
            m_target.localEulerAngles = m_baseAngles;
        }

        public void Kick()
        {
            m_kickTime = 0f;
            m_kickAmplitude = m_kickAngle;
        }

        private IEnumerator SwayRoutine()
        {
            l_time = m_phase;
            l_angles = m_baseAngles;

            while (true)
            {
                l_deltaTime = Time.unscaledDeltaTime;
                l_time += l_deltaTime;
                m_kickTime += l_deltaTime;
                UpdateInertia();

                l_angle = Mathf.Sin(l_time * m_swaysPerSecond * 2f * Mathf.PI) * m_swayAngle;
                l_angle += Mathf.Sin(m_kickTime * m_kicksPerSecond * 2f * Mathf.PI) * m_kickAmplitude * Mathf.Exp(-m_kickDamping * m_kickTime);
                l_angle += l_inertiaAngle;
                l_pulse = 1f + Mathf.Sin(l_time * m_pulsesPerSecond * 2f * Mathf.PI) * m_pulseAmount;

                l_angles.z = m_baseAngles.z + l_angle;
                m_target.localEulerAngles = l_angles;
                m_target.localScale = m_baseScale * l_pulse;

                yield return null;
            }
        }

        private void UpdateInertia()
        {
            if (m_inertiaPerSpeed == 0f || l_deltaTime <= 0f) return;

            l_speed = (m_target.position.x - l_lastPosition.x) / (m_target.parent.lossyScale.x * l_deltaTime);
            l_lastPosition = m_target.position;
            l_inertiaTarget = Mathf.Clamp(-l_speed * m_inertiaPerSpeed, -m_inertiaMaxAngle, m_inertiaMaxAngle);
            l_inertiaVelocity += (m_inertiaStiffness * (l_inertiaTarget - l_inertiaAngle) - m_inertiaDamping * l_inertiaVelocity) * l_deltaTime;
            l_inertiaAngle += l_inertiaVelocity * l_deltaTime;
        }
    }
}
