using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Mirim.Toolbox.UI
{
    public class UIForceReorderLayoutGroup : MonoBehaviour
    {
        [SerializeField] bool m_executeReorderOnEnable = true;

        VerticalLayoutGroup m_verticalGroup;
        HorizontalLayoutGroup m_horizontalGroup;
        ContentSizeFitter m_contentSizeFitter;

        [SerializeField] UnityEvent m_OnFinishReorder;

        private void Awake()
        {
            TryGetComponent<VerticalLayoutGroup>(out m_verticalGroup);
            TryGetComponent<HorizontalLayoutGroup>(out m_horizontalGroup);
            TryGetComponent<ContentSizeFitter>(out m_contentSizeFitter);
        }

        private void OnEnable()
        {
            if(m_executeReorderOnEnable) StartCoroutine(ForceReorderCoroutine());
        }

        [SerializeField] private bool debug;
        public void ForceReoder()
        {
            if(debug) Debug.Log("reoder " + gameObject.name);
            if(!gameObject.activeInHierarchy) return;
            StartCoroutine(ForceReorderCoroutine());
        }

        IEnumerator ForceReorderCoroutine()
        {
            yield return null;

            if(m_verticalGroup != null)
            {
                m_verticalGroup.CalculateLayoutInputVertical();
                m_verticalGroup.SetLayoutVertical();
            }

            if(m_horizontalGroup != null)
            {
                m_horizontalGroup.CalculateLayoutInputHorizontal();
                m_horizontalGroup.SetLayoutHorizontal();
            }

            if (m_contentSizeFitter != null)
            {
                m_contentSizeFitter.SetLayoutHorizontal();
                m_contentSizeFitter.SetLayoutVertical();
            }

            m_OnFinishReorder?.Invoke();
        }
    }
}
