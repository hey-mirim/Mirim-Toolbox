using Mirim.Toolbox.Core;
using UnityEngine;

namespace Mirim.Toolbox.UI
{
    public class FadeManager : Singleton<FadeManager>
    {
        [SerializeField] private bool m_playShortFadeInOnAwake;
        [SerializeField] private UIAnimationBehaviour m_shortFadeAnim;
        [SerializeField] private bool m_playMidFadeInOnAwake;
        [SerializeField] private UIAnimationBehaviour m_midFadeAnim;
        [SerializeField] private bool m_playLongFadeInOnAwake;
        [SerializeField] private UIAnimationBehaviour m_longFadeAnim;

        protected override void OnAwake()
        {
            base.OnAwake();

            if (m_playShortFadeInOnAwake) FadeIn(m_shortFadeAnim, null, null);
            if (m_playMidFadeInOnAwake) FadeIn(m_midFadeAnim, null, null);
            if(m_playLongFadeInOnAwake) FadeIn(m_longFadeAnim, null, null); 

        }

        public void ShortFadeOut(System.Action p_actionOnStart, System.Action p_actionMidFade, System.Action p_actionOnEnd)
        {
            FadeOut(m_shortFadeAnim, p_actionOnStart, p_actionMidFade, p_actionOnEnd);
        }
        public void MidFadeOut(System.Action p_actionOnStart, System.Action p_actionMidFade, System.Action p_actionOnEnd)
        {
            FadeOut(m_midFadeAnim, p_actionOnStart, p_actionMidFade, p_actionOnEnd);
        }
        public void LongFadeOut(System.Action p_actionOnStart, System.Action p_actionMidFade, System.Action p_actionOnEnd)
        {
            FadeOut(m_longFadeAnim, p_actionOnStart, p_actionMidFade, p_actionOnEnd);
        }

        void FadeOut(UIAnimationBehaviour p_uiAnimBehavior, System.Action p_actionOnStart, System.Action p_actionMidFade, System.Action p_actionOnEnd)
        {
            p_actionOnStart?.Invoke();

            p_uiAnimBehavior.PlayAnimations(UIAnimationType.ENTRY, () =>
            {
                p_actionMidFade?.Invoke();
                p_uiAnimBehavior.PlayAnimations(UIAnimationType.LEAVE, () =>
                {
                    p_actionOnEnd?.Invoke();
                });
            });
        }

        void FadeIn(UIAnimationBehaviour p_uiAnimBehavior, System.Action p_actionOnStart, System.Action p_actionOnEnd)
        {
            p_actionOnStart?.Invoke();

            p_uiAnimBehavior.PlayAnimations(UIAnimationType.LEAVE, () =>
            {
                p_actionOnEnd?.Invoke();
            });
        }
    }
}
