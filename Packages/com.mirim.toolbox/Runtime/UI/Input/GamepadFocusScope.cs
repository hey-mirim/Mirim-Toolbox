using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Mirim.Toolbox.UI
{
    public class GamepadFocusScope : MonoBehaviour
    {
        private static readonly List<GamepadFocusScope> m_activeScopes = new();

        [SerializeField] private Canvas m_canvas;
        [SerializeField] private int m_priority;
        [SerializeField] private Selectable m_firstSelected;
        [SerializeField] private UIAnimationBehaviour m_visibilityAnimation;

        private bool m_isShown;

        public static GamepadFocusScope Current
        {
            get
            {
                GamepadFocusScope l_current = null;
                for (int i = 0; i < m_activeScopes.Count; i++)
                {
                    GamepadFocusScope l_scope = m_activeScopes[i];
                    if (!l_scope.IsOpen) continue;
                    if (l_current == null || l_scope.m_priority >= l_current.m_priority) l_current = l_scope;
                }

                return l_current;
            }
        }

        public bool IsOpen => m_visibilityAnimation == null || m_isShown;
        public Camera CanvasCamera => m_canvas != null && m_canvas.renderMode != RenderMode.ScreenSpaceOverlay ? m_canvas.worldCamera : null;
        public Selectable FirstSelected => m_firstSelected;
        public Selectable LastSelected { get; set; }

        private void OnEnable()
        {
            m_activeScopes.Add(this);

            if (m_visibilityAnimation == null) return;
            m_visibilityAnimation.PreEntryAnimations.AddListener(HandleOnPreEntryAnimations);
            m_visibilityAnimation.PreLeaveAnimations.AddListener(HandleOnPreLeaveAnimations);
        }

        private void OnDisable()
        {
            m_activeScopes.Remove(this);
            m_isShown = false;

            if (m_visibilityAnimation == null) return;
            m_visibilityAnimation.PreEntryAnimations.RemoveListener(HandleOnPreEntryAnimations);
            m_visibilityAnimation.PreLeaveAnimations.RemoveListener(HandleOnPreLeaveAnimations);
        }

        private void HandleOnPreEntryAnimations() => m_isShown = true;

        private void HandleOnPreLeaveAnimations() => m_isShown = false;
    }
}
