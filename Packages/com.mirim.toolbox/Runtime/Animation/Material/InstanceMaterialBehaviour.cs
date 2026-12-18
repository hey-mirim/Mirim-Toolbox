using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Mirim.Toolbox.Animation
{
    public class InstanceMaterialBehaviour : MonoBehaviour
    {
        [SerializeField] Image m_image;

        public UnityEvent OnInstanceMaterial;

        void Start()
        {
            if (m_image != null)
            {
                m_image.material = new Material(m_image.material);
                OnInstanceMaterial?.Invoke();
            }
        }
    }
}
