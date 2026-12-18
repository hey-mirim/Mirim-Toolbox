using UnityEngine;

namespace Mirim.Toolbox.UI
{
    public class OutlinedText : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI m_baseTMP, m_outlineTMP;
        [SerializeField] private Color m_color = Color.white, m_outlineColor = Color.black;
        [SerializeField] private bool m_setSize = false;
        [NaughtyAttributes.ShowIf("m_setSize")] [SerializeField] private float m_fontSize = 32;
        [SerializeField] private bool m_setText = false;
        [NaughtyAttributes.ShowIf("m_setText")] [SerializeField] private string m_text = "";
        public string Text
        {
            get => m_baseTMP.text;
            set
            {
                if(m_baseTMP != null) m_baseTMP.text = value;
                if(m_outlineTMP != null) m_outlineTMP.text = value;
            }
        }
        public Color Color
        {
            get => m_baseTMP.color;
            set
            {
                if(m_baseTMP != null) m_baseTMP.color = value;
            }
        }

        public Color OutlineColor
        {
            get => m_outlineTMP.color;
            set
            {
                if(m_outlineTMP != null) m_outlineTMP.color = value;
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (m_baseTMP != null)
            {
                Color = m_color;
                if(m_setSize) m_baseTMP.fontSize = m_fontSize;
            }
            if (m_outlineTMP != null)
            {
                OutlineColor = m_outlineColor;
                if (m_setSize) m_outlineTMP.fontSize = m_fontSize;
            }

            if (m_setText) Text = m_text;
        }
#endif
    }
}
