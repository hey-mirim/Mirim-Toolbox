using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Mirim.Toolbox.Animation
{
    public class ExecuteInOrderAnim : MonoBehaviour
    {
        [System.Serializable]
        class WaitAndExecute
        {
            public float delayToplay;
            public bool waitOneFrameToExecuteNext;
            public List<UnityEvent<bool>> doActionList;
        }

        [SerializeField] bool m_startOnEnable;

        [SerializeField] WaitAndExecute[] m_executeArray;
        [SerializeField] UnityEvent<bool> OnFinishAction;

        Coroutine m_animCoroutine;
        public Coroutine GetAnimCoroutine { get => m_animCoroutine; }

        private void OnEnable()
        {
            if (m_startOnEnable) PlayList();
        }

        public void PlayList()
        {
            if (!gameObject.activeInHierarchy) return;

            if (m_animCoroutine != null) StopCoroutine(m_animCoroutine);
            m_animCoroutine = StartCoroutine(PlayAnimCoroutine());
        }

        public void PlayList(System.Action p_action = null)
        {
            if (!gameObject.activeInHierarchy) return;

            if (m_animCoroutine != null) StopCoroutine(m_animCoroutine);
            m_animCoroutine = StartCoroutine(PlayAnimCoroutine(p_action));
        }

        public Coroutine PlayListCoroutine(System.Action p_action = null)
        {
            if (!gameObject.activeInHierarchy) return null;
            return StartCoroutine(PlayAnimCoroutine(p_action));
        }

        public bool Animating { get; private set; }
        IEnumerator PlayAnimCoroutine(System.Action p_action = null)
        {
            int l_current = 0;

            Animating = true;
            while (l_current < m_executeArray.Length)
            {
                for (float l_time = 0; l_time <= m_executeArray[l_current].delayToplay; l_time += Time.deltaTime)
                {
                    yield return null;
                }

                for (int i = 0; i < m_executeArray[l_current].doActionList.Count; i++)
                {
                    m_executeArray[l_current].doActionList[i]?.Invoke(true);
                    if (m_executeArray[l_current].waitOneFrameToExecuteNext) yield return null;
                }
                l_current++;
            }

            yield return null;

            Animating = false;
            OnFinishAction?.Invoke(true);
            p_action?.Invoke();
        }

    }

#if UNITY_EDITOR

    [UnityEditor.CustomEditor(typeof(ExecuteInOrderAnim))]
    public class ExecuteInOrderAnimEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (GUILayout.Button("Play Anim"))
            {
                (target as ExecuteInOrderAnim).PlayList();
            }
        }
    }
#endif
}
