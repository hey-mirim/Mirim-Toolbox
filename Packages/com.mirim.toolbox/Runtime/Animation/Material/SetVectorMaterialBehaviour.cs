using UnityEngine;
using UnityEngine.UI;

namespace Mirim.Toolbox.Animation
{
    public class SetVectorMaterialBehaviour : MonoBehaviour
    {
        [System.Serializable]
        struct VectorToSet
        {
            public string variableName;
            public Vector4 vectorToRandMin;
            public Vector4 vectorToRandMax;

        }

        [SerializeField] Image m_image;
        [SerializeField] VectorToSet[] m_vectorToSetArray;

        Vector4 l_tempVector;
        public void SetVariables()
        {
            for(int i = 0; i < m_vectorToSetArray.Length; i++)
            {
                l_tempVector.x = Random.Range(m_vectorToSetArray[i].vectorToRandMin.x, m_vectorToSetArray[i].vectorToRandMax.x);
                l_tempVector.y = Random.Range(m_vectorToSetArray[i].vectorToRandMin.y, m_vectorToSetArray[i].vectorToRandMax.y);
                l_tempVector.z = Random.Range(m_vectorToSetArray[i].vectorToRandMin.z, m_vectorToSetArray[i].vectorToRandMax.z);
                l_tempVector.w = Random.Range(m_vectorToSetArray[i].vectorToRandMin.w, m_vectorToSetArray[i].vectorToRandMax.w);

                m_image.material.SetVector(m_vectorToSetArray[i].variableName, l_tempVector);
            }
        }
    }
}
