using UnityEngine;

namespace Mirim.Toolbox.UI
{
    public class UIPanel : MonoBehaviour
    {
        [SerializeField] protected bool m_subscribedToEvents = false;
        public bool SubscribedToEvents { get => m_subscribedToEvents; } 
    }
}
