using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Mirim.Toolbox.UI
{
    [RequireComponent(typeof(Image))]
    public class UISpriteAtlasUVPass : MonoBehaviour
    {
        [SerializeField] private Image m_image;
        private int m_uvRectID;

        void Start()
        {
            m_image = GetComponent<Image>();
            m_uvRectID = Shader.PropertyToID("_SpriteUVRect");
            CalcSpriteRect();
        }

        Vector4 l_uvBounds;
        public void CalcSpriteRect()
        {
            l_uvBounds = DataUtility.GetOuterUV(m_image.sprite);
            m_image.material.SetVector(m_uvRectID, l_uvBounds);
        }

#if UNITY_EDITOR

        [Button]
        public void DEBUGCalcSpriteRect()
        {
            m_uvRectID = Shader.PropertyToID("_SpriteUVRect");

            l_uvBounds = DataUtility.GetOuterUV(m_image.sprite);
            m_image.material.SetVector(m_uvRectID, l_uvBounds);
        }

#endif

    }
}
