using System.Collections;
using UnityEngine;

namespace Mirim.Toolbox.UI
{
    public class UIDragTilt : MonoBehaviour
    {
        [SerializeField] private RectTransform m_target;
        [SerializeField] private float m_maxAngle;
        [SerializeField] private float m_velocityMultiplier;
        [SerializeField, Min(0f)] private float m_velocitySmoothing;
        [SerializeField, Min(0f)] private float m_stiffness;
        [SerializeField, Min(0f)] private float m_damping;

        private Coroutine m_tiltRoutine;
        private Vector3 l_lastPosition;
        private float l_velocityX;
        private float l_angle;
        private float l_angularVelocity;
        private float l_targetAngle;
        private float l_deltaTime;

        private void OnEnable()
        {
            l_lastPosition = m_target.localPosition;
            l_velocityX = 0f;
            l_angle = 0f;
            l_angularVelocity = 0f;
            ApplyAngle(0f);
            m_tiltRoutine = StartCoroutine(TiltRoutine());
        }

        private void OnDisable()
        {
            if (m_tiltRoutine != null) StopCoroutine(m_tiltRoutine);
            m_tiltRoutine = null;
            ApplyAngle(0f);
        }

        private IEnumerator TiltRoutine()
        {
            while (true)
            {
                yield return null;

                l_deltaTime = Time.deltaTime;
                if (l_deltaTime <= 0f) continue;

                l_velocityX = Mathf.Lerp(l_velocityX, (m_target.localPosition.x - l_lastPosition.x) / l_deltaTime, 1f - Mathf.Exp(-m_velocitySmoothing * l_deltaTime));
                l_lastPosition = m_target.localPosition;

                l_targetAngle = Mathf.Clamp(-l_velocityX * m_velocityMultiplier, -m_maxAngle, m_maxAngle);
                l_angularVelocity += (m_stiffness * (l_targetAngle - l_angle) - m_damping * l_angularVelocity) * l_deltaTime;
                l_angle += l_angularVelocity * l_deltaTime;

                ApplyAngle(l_angle);
            }
        }

        private void ApplyAngle(float p_angle) => m_target.localEulerAngles = new Vector3(0f, 0f, p_angle);
    }
}
