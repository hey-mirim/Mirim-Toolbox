using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Sprites;

namespace Mirim.Toolbox.Animation
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteAtlasUVPass : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer m_spriteRenderer;
        private int m_uvRectID;

        void Start()
        {
            m_spriteRenderer = GetComponent<SpriteRenderer>();
            m_uvRectID = Shader.PropertyToID("_SpriteUVRect");
            CalcSpriteRect();
        }

        Vector4 l_uvBounds;
        public void CalcSpriteRect()
        {
            l_uvBounds = DataUtility.GetOuterUV(m_spriteRenderer.sprite);
            m_spriteRenderer.material.SetVector(m_uvRectID, l_uvBounds);
        }

#if UNITY_EDITOR

        [Button]
        public void DEBUGCalcSpriteRect()
        {
            m_uvRectID = Shader.PropertyToID("_SpriteUVRect");

            l_uvBounds = DataUtility.GetOuterUV(m_spriteRenderer.sprite);
            m_spriteRenderer.sharedMaterial.SetVector(m_uvRectID, l_uvBounds);
        }

#endif

    }
}
