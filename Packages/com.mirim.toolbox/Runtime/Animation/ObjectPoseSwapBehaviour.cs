using System.Collections;
using UnityEngine;

namespace Mirim.Toolbox.Animation
{
    public class ObjectPoseSwapBehaviour : MonoBehaviour
    {
        [Header("Poses")]
        [SerializeField] private GameObject m_restPose;
        [SerializeField] private GameObject m_gesturePose;

        [Header("Timing")]
        [SerializeField] private Vector2 m_restSecondsRange = new(2f, 5f);
        [SerializeField] private Vector2 m_gestureSecondsRange = new(0.4f, 0.8f);

        [Header("Playback")]
        [SerializeField] private bool m_playOnEnable = true;
        [SerializeField] private bool m_useUnscaledTime;

        private Coroutine m_routine;

        private void OnEnable()
        {
            if (m_playOnEnable) Play();
        }

        private void OnDisable()
        {
            Stop();
        }

        public void Play()
        {
            if (m_routine != null) return;

            ShowPose(false);
            m_routine = StartCoroutine(SwapRoutine());
        }

        public void Stop()
        {
            if (m_routine != null)
            {
                StopCoroutine(m_routine);
                m_routine = null;
            }

            ShowPose(true);
        }

        private IEnumerator SwapRoutine()
        {
            while (true)
            {
                yield return Wait(m_restSecondsRange);
                ShowPose(true);

                yield return Wait(m_gestureSecondsRange);
                ShowPose(false);
            }
        }

        private IEnumerator Wait(Vector2 p_secondsRange)
        {
            float l_seconds = Random.Range(Mathf.Max(0f, p_secondsRange.x), Mathf.Max(p_secondsRange.x, p_secondsRange.y));

            for (float l_elapsed = 0f; l_elapsed < l_seconds; l_elapsed += m_useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime)
                yield return null;
        }

        private void ShowPose(bool p_gesture)
        {
            if (m_restPose != null) m_restPose.SetActive(!p_gesture);
            if (m_gesturePose != null) m_gesturePose.SetActive(p_gesture);
        }
    }
}
