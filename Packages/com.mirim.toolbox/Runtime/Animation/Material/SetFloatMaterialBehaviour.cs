using UnityEngine;
using UnityEngine.UI;

namespace Mirim.Toolbox.Animation
{
    public class SetFloatMaterialBehaviour : MonoBehaviour
    {
        [System.Serializable]
        struct FloatToSet
        {
            public string variableName;
            public Vector2 floatToRand;
            public bool setPropertyBlock;
        }

        [SerializeField] bool m_setOnStart;
        [SerializeField] Image m_image;
        [SerializeField] SpriteRenderer m_sprite;
        [SerializeField] FloatToSet[] m_floatToSetArray;

        private void Start()
        {
            if(m_setOnStart)
            {
                SetVariables();
            }
        }

        MaterialPropertyBlock l_tempPropertyBlock;
        public void SetVariables()
        {
            l_tempPropertyBlock = new MaterialPropertyBlock();
            for (int i = 0; i < m_floatToSetArray.Length; i++)
            {
                if(m_image != null) m_image.material.SetFloat(m_floatToSetArray[i].variableName, Random.Range(m_floatToSetArray[i].floatToRand.x, m_floatToSetArray[i].floatToRand.y));
                if(m_sprite != null)
                {
                    if (m_floatToSetArray[i].setPropertyBlock)
                    {
                        m_sprite.GetPropertyBlock(l_tempPropertyBlock);
                        l_tempPropertyBlock.SetFloat(m_floatToSetArray[i].variableName, Random.Range(m_floatToSetArray[i].floatToRand.x, m_floatToSetArray[i].floatToRand.y));
                        m_sprite.SetPropertyBlock(l_tempPropertyBlock);
                    }
                    else m_sprite.material.SetFloat(m_floatToSetArray[i].variableName, Random.Range(m_floatToSetArray[i].floatToRand.x, m_floatToSetArray[i].floatToRand.y));
                }
            }
        }
    }
}
