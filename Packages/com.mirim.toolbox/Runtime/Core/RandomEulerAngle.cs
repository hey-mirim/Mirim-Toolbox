using NaughtyAttributes;
using UnityEngine;

namespace Mirim.Toolbox.Core
{
    public class RandomEulerAngle : MonoBehaviour
    {
        [SerializeField] bool m_useLocalEuler;
        [SerializeField] Vector3 m_minEuler, m_maxEuler;

        Vector3 l_tempEuler;
        [Button]
        public void RandomEuler()
        {
            l_tempEuler.x = Random.Range(m_minEuler.x, m_maxEuler.x);
            l_tempEuler.y = Random.Range(m_minEuler.y, m_maxEuler.y);
            l_tempEuler.z = Random.Range(m_minEuler.z, m_maxEuler.z);

            if (!m_useLocalEuler) transform.eulerAngles = l_tempEuler;
            else transform.localEulerAngles = l_tempEuler;
        }
    }
}
