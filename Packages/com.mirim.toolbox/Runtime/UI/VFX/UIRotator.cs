using UnityEngine;

namespace Mirim.Toolbox.UI
{
    public class UIRotator : MonoBehaviour
    {
        [SerializeField] Vector3 m_rotateSpeed;
        [SerializeField] bool m_ignoreTimeScale;
        [SerializeField] RectTransform m_rectTransform;

        void Update()
        {
            m_rectTransform.Rotate(m_rotateSpeed * (m_ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime));
        }
    }
}
