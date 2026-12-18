using UnityEngine;

namespace Mirim.Toolbox.UI
{
    public class UIScaleToCover : MonoBehaviour
    {
        [SerializeField] private Vector2 m_referenceSize = new Vector2(1920f, 1080f);

        private void OnEnable() => ApplyScale();

        private void OnRectTransformDimensionsChange() => ApplyScale();

        private void ApplyScale()
        {
            RectTransform l_rectTransform = transform as RectTransform;
            Vector2 l_size = l_rectTransform.rect.size;
            if (l_size.x <= 0f || l_size.y <= 0f) return;

            float l_scale = Mathf.Max(l_size.x / m_referenceSize.x, l_size.y / m_referenceSize.y);
            l_rectTransform.localScale = new Vector3(l_scale, l_scale, 1f);
        }
    }
}
