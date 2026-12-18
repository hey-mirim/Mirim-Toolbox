using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Mirim.Toolbox.Core
{
    public class OnEnableBehavior : MonoBehaviour
    {
        [SerializeField] UnityEvent m_onEnableAction;
        [SerializeField] UnityEvent m_onDisableAction;

        [Header("Timer")]
        [SerializeField] bool m_useTimerOnEnable = false;
        [SerializeField] float m_waitTimeOnEnable = 1f;
        [SerializeField] UnityEvent m_onEnableAfterTimeAction;

        Coroutine m_onEnableCorotuine;

        private void OnEnable()
        {
            m_onEnableAction?.Invoke();

            if (m_useTimerOnEnable)
            {
                if (m_onEnableCorotuine != null) StopCoroutine(m_onEnableCorotuine);
                m_onEnableCorotuine = StartCoroutine(OnEnableCoroutine());
            }
        }

        IEnumerator OnEnableCoroutine()
        {
            for(float l_time = 0; l_time < m_waitTimeOnEnable; l_time++) yield return null;
            m_onEnableAfterTimeAction?.Invoke();
        }

        private void OnDisable()
        {
            if (m_onEnableCorotuine != null) StopCoroutine(m_onEnableCorotuine);
            m_onDisableAction?.Invoke();
        }
    }
}
