using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Events;
using TMPro;

namespace Mirim.Toolbox.Animation
{
    public class DelayedAction
    {
        public enum TriggerPoint { AtStart, AfterFinishing }
        public Action action;
        public TriggerPoint triggerPoint = TriggerPoint.AtStart;
        public float delay;
        public bool useUnscaledTime;
    }

    [Serializable]
    public class SerializableDelayedAction
    {
        public enum TriggerPoint { AtStart, AfterFinishing }
        public UnityEvent onExecute;
        public TriggerPoint triggerPoint = TriggerPoint.AfterFinishing;
        public float delay;
        public bool useUnscaledTime;
        public bool useGameTime;
    }


    [Serializable]
    public class ObjectAnimation
    {
        [Header("General")]
        public GameObject element;
        public bool useUnscaledTime = false;
        [HideInInspector] public float multiplyTime = 1;

        [Header("Fade")]
        public bool shouldFade;
        [ShowIf("shouldFade")] public bool setInitialFade;
        [ShowIf("shouldFade")][AllowNesting][Range(0, 1)] public float startAlpha;
        [ShowIf("shouldFade")][AllowNesting][Range(0, 1)] public float endAlpha;
        [ShowIf("shouldFade")][AllowNesting] public float fadeAnimationTime;
        [ShowIf("shouldFade")][AllowNesting] public AnimationCurve fadeAnimationCurve;
        [ShowIf("shouldFade")][AllowNesting] public float fadeDelayTime;

        [Header("Color (Need a Sprite Renderer or TextMeshPro Component)")]
        public bool shouldColor;
        [ShowIf("shouldColor")] public bool setInitialColor;
        [ShowIf("shouldColor")][DisableIf("setInitialColor")][AllowNesting] public Color startColor;
        [ShowIf("shouldColor")][AllowNesting] public Color endColor;
        [ShowIf("shouldColor")][AllowNesting] public float colorAnimationTime;
        [ShowIf("shouldColor")][AllowNesting] public AnimationCurve colorAnimationCurve;
        [ShowIf("shouldColor")][AllowNesting] public float colorDelayTime;

        [Header("Move")]
        public bool shouldMove;
        [ShowIf("shouldMove")][AllowNesting] public bool useLocalPosition;
        [ShowIf("shouldMove")][AllowNesting] public bool setInitialPosition;
        [ShowIf("shouldMove")][EnableIf("useLocalPosition")][AllowNesting] public Vector3 startLocalPosition;
        [ShowIf("shouldMove")][EnableIf("useLocalPosition")][AllowNesting] public Vector3 finalLocalPosition;
        [ShowIf("shouldMove")][DisableIf(EConditionOperator.Or, new string[] { "useLocalPosition", "setInitialPosition" })][AllowNesting] public Vector3 startPosition;
        [ShowIf("shouldMove")][DisableIf("useLocalPosition")][AllowNesting] public bool useWorldTransformFinalPosition;
        [ShowIf("shouldMove")][DisableIf(EConditionOperator.Or, new string[] { "useLocalPosition", "useWorldTransformFinalPosition" })][AllowNesting] public Vector3 finalPosition;
        [ShowIf(EConditionOperator.And, new string[] { "shouldMove", "useWorldTransformFinalPosition" })][DisableIf("useLocalPosition")][AllowNesting] public Transform finalPositionTransform;
        [ShowIf("shouldMove")][AllowNesting] public float moveAnimationTime;
        [ShowIf("shouldMove")][AllowNesting] public AnimationCurve moveAnimationCurve;
        [ShowIf("shouldMove")][AllowNesting] public float moveDelayTime;

        [Header("Scale")]
        public bool shouldScale;
        [ShowIf("shouldScale")] public bool setInitialScale;
        [ShowIf("shouldScale")] public bool returnToOriginScale;
        [ShowIf("shouldScale")][AllowNesting] public Vector3 startScale;
        [ShowIf("shouldScale")][AllowNesting] public Vector3 finalScale;
        [ShowIf("shouldScale")][AllowNesting] public float scaleAnimationTime;
        [ShowIf("shouldScale")][AllowNesting] public AnimationCurve scaleAnimationCurve;
        [ShowIf("shouldScale")][AllowNesting] public float scaleDelayTime;

        [Header("Rotate")]
        public bool shouldRotate;
        public bool useLocalRotate;
        [ShowIf("shouldRotate")] public bool returnToOriginPosition;
        [ShowIf("shouldRotate")][EnableIf("useLocalRotate")][AllowNesting] public Vector3 startLocalRotate;
        [ShowIf("shouldRotate")][EnableIf("useLocalRotate")][AllowNesting] public Vector3 finalLocalRotate;
        [ShowIf("shouldRotate")][DisableIf("useLocalRotate")][AllowNesting] public Vector3 startRotate;
        [ShowIf("shouldRotate")][DisableIf("useLocalRotate")][AllowNesting] public Vector3 finalRotate;
        [ShowIf("shouldRotate")][AllowNesting] public float rotateAnimationTime;
        [ShowIf("shouldRotate")][AllowNesting] public AnimationCurve rotateAnimationCurve;
        [ShowIf("shouldRotate")][AllowNesting] public float rotateDelayTime;

        [Header("Shake")]
        public bool shouldShake;
        [ShowIf("shouldShake")][AllowNesting] public float shakeIntensity = 0.1f;
        [ShowIf("shouldShake")][AllowNesting] public float shakeSpeed = 20f;
        [ShowIf("shouldShake")][AllowNesting] public float shakeAnimationTime = 1f;
        [ShowIf("shouldShake")][AllowNesting] public AnimationCurve shakeAnimationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [ShowIf("shouldShake")][AllowNesting] public float shakeDelayTime;
        [ShowIf("shouldShake")][AllowNesting] public bool shakeResetPositionAtTheEnd;

        public Coroutine animCoroutine;

        bool l_usesCurve = false;
        float l_timeCounter = 0, l_initialFade = 0;
        SpriteRenderer l_sprite;
        TextMeshPro l_text;
        Vector3 l_initialPosition, l_initialScale, l_currentPosition, l_shakeOffset;
        Color l_tempColor, l_initialColor;
        private Vector2 perlinSeed;
        float l_shakeProgress, l_currentShakeIntensity;
        float l_timeInput, l_noiseX, l_noiseY, l_noiseZ;

        bool l_isFadeComplete;
        bool l_isMoveComplete;
        bool l_isScaleComplete;
        bool l_isRotateComplete;
        bool l_isShakeComplete;
        bool l_isColorComplete;

        public IEnumerator AnimateUIElement(ObjectAnimation p_animation)
        {
            if (p_animation.element == null) yield break;

            float l_fadeTimeCounter = 0,
                    l_colorTimeCounter = 0,
                    l_moveTimeCounter = 0,
                    l_scaleTimeCounter = 0,
                    l_rotateTimeCounter = 0,
                    l_shakeTimeCounter = 0;

            l_isFadeComplete = !p_animation.shouldFade;
            l_isColorComplete = !p_animation.shouldColor;
            l_isMoveComplete = !p_animation.shouldMove;
            l_isScaleComplete = !p_animation.shouldScale;
            l_isRotateComplete = !p_animation.shouldRotate;
            l_isShakeComplete = !p_animation.shouldShake;

            l_timeCounter = 0;

            if (l_sprite == null) p_animation.element.TryGetComponent(out l_sprite);
            if (l_text == null) p_animation.element.TryGetComponent(out l_text);

            if (p_animation.shouldFade)
            {
                Color baseColor = GetGraphicColor();
                if (setInitialFade) l_initialFade = baseColor.a;
                else l_initialFade = p_animation.startAlpha;
            }

            if (p_animation.shouldColor)
            {
                if (setInitialColor) l_initialColor = GetGraphicColor();
                else l_initialColor = p_animation.startColor;
            }

            if (p_animation.shouldMove)
            {
                if (p_animation.useLocalPosition)
                {
                    if (setInitialPosition) l_initialPosition = p_animation.element.transform.localPosition;
                    else l_initialPosition = p_animation.startLocalPosition;
                }
                else
                {
                    if (setInitialPosition) l_initialPosition = p_animation.element.transform.position;
                    else l_initialPosition = p_animation.startPosition;

                    if (useWorldTransformFinalPosition && p_animation.finalPositionTransform != null)
                    {
                        p_animation.finalPosition = p_animation.finalPositionTransform.position;
                    }
                }
            }

            if (p_animation.shouldScale)
            {
                if (setInitialScale) l_initialScale = p_animation.element.transform.localScale;
                else l_initialScale = p_animation.startScale;
            }

            if (p_animation.shouldShake)
            {
                if (p_animation.useLocalPosition)
                {
                    l_currentPosition = p_animation.shouldMove ? l_initialPosition : p_animation.element.transform.localPosition;
                }
                else
                {
                    l_currentPosition = p_animation.shouldMove ? l_initialPosition : p_animation.element.transform.position;
                }

                perlinSeed = new Vector2(UnityEngine.Random.value * 100f, UnityEngine.Random.value * 100f);
            }

            while (!l_isFadeComplete || !l_isColorComplete || !l_isMoveComplete || !l_isScaleComplete || !l_isRotateComplete || !l_isShakeComplete)
            {
                Color finalFrameColor = GetGraphicColor();
                bool colorNeedsUpdate = false;

                if (!l_isFadeComplete)
                {
                    if (l_timeCounter >= p_animation.fadeDelayTime)
                    {
                        l_fadeTimeCounter = l_timeCounter - p_animation.fadeDelayTime;
                        float progress = (p_animation.fadeAnimationTime > 0) ? l_fadeTimeCounter / p_animation.fadeAnimationTime : 1f;
                        float clampedProgress = Mathf.Clamp01(progress);

                        l_usesCurve = p_animation.fadeAnimationCurve != null && p_animation.fadeAnimationCurve.length > 0;
                        float evaluatedProgress = l_usesCurve ? p_animation.fadeAnimationCurve.Evaluate(clampedProgress) : clampedProgress;

                        finalFrameColor.a = Mathf.LerpUnclamped(l_initialFade, p_animation.endAlpha, evaluatedProgress);
                        colorNeedsUpdate = true;

                        if (progress >= 1.0f)
                        {
                            l_isFadeComplete = true;
                        }
                    }
                }

                if (!l_isColorComplete)
                {
                    if (l_timeCounter >= p_animation.colorDelayTime)
                    {
                        l_colorTimeCounter = l_timeCounter - p_animation.colorDelayTime;
                        float progress = (p_animation.colorAnimationTime > 0) ? l_colorTimeCounter / p_animation.colorAnimationTime : 1f;
                        float clampedProgress = Mathf.Clamp01(progress);

                        l_usesCurve = p_animation.colorAnimationCurve != null && p_animation.colorAnimationCurve.length > 0;
                        float evaluatedProgress = l_usesCurve ? p_animation.colorAnimationCurve.Evaluate(clampedProgress) : clampedProgress;

                        Color newColor = Color.LerpUnclamped(l_initialColor, p_animation.endColor, evaluatedProgress);

                        finalFrameColor.r = newColor.r;
                        finalFrameColor.g = newColor.g;
                        finalFrameColor.b = newColor.b;
                        if (!p_animation.shouldFade) finalFrameColor.a = newColor.a;

                        colorNeedsUpdate = true;

                        if (progress >= 1.0f)
                        {
                            l_isColorComplete = true;
                        }
                    }
                }

                if (colorNeedsUpdate)
                {
                    SetGraphicColor(finalFrameColor);
                }

                if (!l_isMoveComplete)
                {
                    if (l_timeCounter >= p_animation.moveDelayTime)
                    {
                        l_moveTimeCounter = l_timeCounter - p_animation.moveDelayTime;
                        float progress = (p_animation.moveAnimationTime > 0) ? l_moveTimeCounter / p_animation.moveAnimationTime : 1f;
                        l_usesCurve = p_animation.moveAnimationCurve != null && p_animation.moveAnimationCurve.length > 0;
                        float evaluatedProgress = l_usesCurve ? p_animation.moveAnimationCurve.Evaluate(progress) : progress;

                        Vector3 targetPosition = p_animation.useLocalPosition ? p_animation.finalLocalPosition : p_animation.finalPosition;
                        l_currentPosition = Vector3.LerpUnclamped(l_initialPosition, targetPosition, evaluatedProgress);

                        if (p_animation.useLocalPosition) p_animation.element.transform.localPosition = l_currentPosition;
                        else p_animation.element.transform.position = l_currentPosition;

                        if (progress >= 1.0f) l_isMoveComplete = true;
                    }
                }

                if (!l_isShakeComplete)
                {
                    if (l_timeCounter >= p_animation.shakeDelayTime)
                    {
                        l_shakeTimeCounter = l_timeCounter - p_animation.shakeDelayTime;
                        l_shakeProgress = Mathf.Clamp01((p_animation.shakeAnimationTime > 0) ? l_shakeTimeCounter / p_animation.shakeAnimationTime : 1f);

                        l_currentShakeIntensity = p_animation.shakeIntensity * p_animation.shakeAnimationCurve.Evaluate(l_shakeProgress);

                        l_timeInput = (p_animation.useUnscaledTime ? Time.unscaledTime : Time.time) * p_animation.shakeSpeed;

                        l_noiseX = (Mathf.PerlinNoise(perlinSeed.x + l_timeInput, perlinSeed.y) * 2f) - 1f;
                        l_noiseY = (Mathf.PerlinNoise(perlinSeed.x, perlinSeed.y + l_timeInput) * 2f) - 1f;
                        l_noiseZ = (Mathf.PerlinNoise(perlinSeed.x - l_timeInput, perlinSeed.y - l_timeInput) * 2f) - 1f;

                        l_shakeOffset.Set(l_noiseX, l_noiseY, l_noiseZ);
                        l_shakeOffset *= l_currentShakeIntensity;

                        Vector3 basePosition = l_currentPosition;
                        if (p_animation.shouldMove && l_isMoveComplete)
                        {
                            basePosition = p_animation.useLocalPosition ? p_animation.finalLocalPosition : p_animation.finalPosition;
                        }

                        if (p_animation.useLocalPosition) p_animation.element.transform.localPosition = basePosition + l_shakeOffset;
                        else p_animation.element.transform.position = basePosition + l_shakeOffset;

                        if (l_shakeProgress >= 1.0f)
                        {
                            if (p_animation.shakeResetPositionAtTheEnd)
                            {
                                if (p_animation.useLocalPosition) p_animation.element.transform.localPosition = l_currentPosition;
                                else p_animation.element.transform.position = l_currentPosition;
                            }
                            else
                            {
                                if (p_animation.useLocalPosition) p_animation.element.transform.localPosition = basePosition;
                                else p_animation.element.transform.position = basePosition;
                            }

                            l_isShakeComplete = true;
                        }
                    }
                }

                if (!l_isScaleComplete)
                {
                    if (l_timeCounter >= p_animation.scaleDelayTime)
                    {
                        l_scaleTimeCounter = l_timeCounter - p_animation.scaleDelayTime;
                        float progress = (p_animation.scaleAnimationTime > 0) ? l_scaleTimeCounter / p_animation.scaleAnimationTime : 1f;
                        l_usesCurve = p_animation.scaleAnimationCurve != null && p_animation.scaleAnimationCurve.length > 0;

                        Vector3 newScale;
                        float evaluationPoint = l_usesCurve ? p_animation.scaleAnimationCurve.Evaluate(progress) : progress;

                        if (p_animation.returnToOriginScale)
                        {
                            float pingPongProgress = Mathf.PingPong(progress * 2.0f, 1.0f);
                            evaluationPoint = l_usesCurve ? p_animation.scaleAnimationCurve.Evaluate(pingPongProgress) : pingPongProgress;
                        }

                        newScale = Vector3.LerpUnclamped(l_initialScale, p_animation.finalScale, evaluationPoint);
                        p_animation.element.transform.localScale = newScale;

                        if (progress >= 1.0f) l_isScaleComplete = true;
                    }
                }

                if (!l_isRotateComplete)
                {
                    if (l_timeCounter >= p_animation.rotateDelayTime)
                    {
                        l_rotateTimeCounter = l_timeCounter - p_animation.rotateDelayTime;
                        float progress = (p_animation.rotateAnimationTime > 0) ? l_rotateTimeCounter / p_animation.rotateAnimationTime : 1f;

                        Quaternion startQuat = Quaternion.Euler(p_animation.useLocalRotate ? p_animation.startLocalRotate : p_animation.startRotate);
                        Quaternion finalQuat = Quaternion.Euler(p_animation.useLocalRotate ? p_animation.finalLocalRotate : p_animation.finalRotate);

                        l_usesCurve = p_animation.rotateAnimationCurve != null && p_animation.rotateAnimationCurve.length > 0;
                        float interpolationFactor;

                        if (p_animation.returnToOriginPosition)
                        {
                            float pingPongProgress = Mathf.PingPong(progress * 2.0f, 1.0f);
                            interpolationFactor = l_usesCurve ? p_animation.rotateAnimationCurve.Evaluate(pingPongProgress) : pingPongProgress;
                        }
                        else
                        {
                            interpolationFactor = l_usesCurve ? p_animation.rotateAnimationCurve.Evaluate(progress) : progress;
                        }

                        Quaternion newRotation = Quaternion.SlerpUnclamped(startQuat, finalQuat, interpolationFactor);

                        if (p_animation.useLocalRotate) p_animation.element.transform.localRotation = newRotation;
                        else p_animation.element.transform.rotation = newRotation;

                        if (progress >= 1.0f) l_isRotateComplete = true;
                    }
                }

                if (!useUnscaledTime) l_timeCounter += Time.deltaTime * multiplyTime;
                else l_timeCounter += Time.unscaledDeltaTime * multiplyTime;

                yield return null;
            }

            animCoroutine = null;
        }

        public void SetInitialTranforms(ObjectAnimation p_animation)
        {
            if (p_animation.element == null) return;
            if (l_sprite == null) p_animation.element.TryGetComponent(out l_sprite);
            if (l_text == null) p_animation.element.TryGetComponent(out l_text);

            l_timeCounter = 0;

            Color initialGraphicColor = GetGraphicColor();

            if (p_animation.shouldFade)
            {
                if (setInitialFade) l_initialFade = initialGraphicColor.a;
                else l_initialFade = p_animation.startAlpha;
                initialGraphicColor.a = l_initialFade;
            }

            if (p_animation.shouldColor)
            {
                Color startColor;
                if (setInitialColor) startColor = GetGraphicColor();
                else startColor = p_animation.startColor;

                initialGraphicColor.r = startColor.r;
                initialGraphicColor.g = startColor.g;
                initialGraphicColor.b = startColor.b;
                if (!p_animation.shouldFade) initialGraphicColor.a = startColor.a;
            }

            SetGraphicColor(initialGraphicColor);

            if (p_animation.shouldMove)
            {
                if (p_animation.useLocalPosition)
                {
                    if (setInitialPosition) l_initialPosition = p_animation.element.transform.localPosition;
                    else l_initialPosition = p_animation.startLocalPosition;
                    p_animation.element.transform.localPosition = l_initialPosition;
                }
                else
                {
                    if (setInitialPosition) l_initialPosition = p_animation.element.transform.position;
                    else l_initialPosition = p_animation.startPosition;
                    p_animation.element.transform.position = l_initialPosition;
                }
            }

            if (p_animation.shouldScale)
            {
                if (setInitialScale) l_initialScale = p_animation.element.transform.localScale;
                else l_initialScale = p_animation.startScale;
                p_animation.element.transform.localScale = l_initialScale;
            }

            if (p_animation.shouldRotate)
            {
                if (p_animation.useLocalRotate)
                {
                    p_animation.element.transform.localRotation = Quaternion.Euler(p_animation.startLocalRotate);
                }
                else
                {
                    p_animation.element.transform.rotation = Quaternion.Euler(p_animation.startRotate);
                }
            }
        }

        public void SetFinalTransforms(ObjectAnimation p_animation)
        {
            if (p_animation.element == null) return;
            if (l_sprite == null) p_animation.element.TryGetComponent(out l_sprite);
            if (l_text == null) p_animation.element.TryGetComponent(out l_text);

            l_timeCounter = 0;

            Color finalGraphicColor = GetGraphicColor();

            if (p_animation.shouldFade)
            {
                l_usesCurve = p_animation.fadeAnimationCurve != null && p_animation.fadeAnimationCurve.length > 0;
                float finalAlphaEvaluation = l_usesCurve ? p_animation.fadeAnimationCurve.Evaluate(1f) : 1f;
                float initialAlpha = p_animation.setInitialFade ? GetGraphicColor().a : p_animation.startAlpha;
                finalGraphicColor.a = Mathf.LerpUnclamped(initialAlpha, p_animation.endAlpha, finalAlphaEvaluation);
            }

            if (p_animation.shouldColor)
            {
                l_usesCurve = p_animation.colorAnimationCurve != null && p_animation.colorAnimationCurve.length > 0;
                float finalColorEvaluation = l_usesCurve ? p_animation.colorAnimationCurve.Evaluate(1f) : 1f;
                Color initialColor = p_animation.setInitialColor ? GetGraphicColor() : p_animation.startColor;
                Color finalColor = Color.LerpUnclamped(initialColor, p_animation.endColor, finalColorEvaluation);

                finalGraphicColor.r = finalColor.r;
                finalGraphicColor.g = finalColor.g;
                finalGraphicColor.b = finalColor.b;
                if (!p_animation.shouldFade) finalGraphicColor.a = finalColor.a;
            }

            SetGraphicColor(finalGraphicColor);

            if (p_animation.shouldMove)
            {
                if (p_animation.useLocalPosition)
                {
                    p_animation.element.transform.localPosition = p_animation.finalLocalPosition;
                }
                else
                {
                    if (useWorldTransformFinalPosition && p_animation.finalPositionTransform != null)
                    {
                        p_animation.finalPosition = p_animation.finalPositionTransform.position;
                    }
                    p_animation.element.transform.position = p_animation.finalPosition;
                }
            }

            if (p_animation.shouldScale)
            {
                if (p_animation.returnToOriginScale)
                {
                    p_animation.element.transform.localScale = p_animation.startScale;
                }
                else
                {
                    p_animation.element.transform.localScale = p_animation.finalScale;
                }
            }

            if (p_animation.shouldRotate)
            {
                if (p_animation.returnToOriginPosition)
                {
                    if (p_animation.useLocalRotate) p_animation.element.transform.localRotation = Quaternion.Euler(p_animation.startLocalRotate);
                    else p_animation.element.transform.rotation = Quaternion.Euler(p_animation.startRotate);
                }
                else
                {
                    if (p_animation.useLocalRotate) p_animation.element.transform.localRotation = Quaternion.Euler(p_animation.finalLocalRotate);
                    else p_animation.element.transform.rotation = Quaternion.Euler(p_animation.finalRotate);
                }
            }
        }

        public void SetGraphicColor(Color p_color)
        {
            if (l_sprite != null) l_sprite.color = p_color;
            if (l_text != null) l_text.color = p_color;
        }

        public Color GetGraphicColor()
        {
            if (l_sprite != null) return l_sprite.color;
            if (l_text != null) return l_text.color;
            return Color.clear;
        }
    }

    public class ObjectAnimationBehaviour : MonoBehaviour
    {
        public float multiplyTime = 1f;

        public AnimationType CurrentState = AnimationType.LEAVE;

        public enum AnimationType { ENTRY, LEAVE }

        public bool enableAnimationsOnStart;
        public bool entryAnimationsOnEnable;
        public List<ObjectAnimation> entryUiAnimationsList;
        public List<ObjectAnimation> leaveUiAnimationsList;

        [Header("Actions")]
        public UnityEvent<bool> OnEntryAnimationsStarted;
        public UnityEvent<bool> OnEntryAnimationsFinished;
        public UnityEvent<bool> OnLeaveAnimationsStarted;
        public UnityEvent<bool> OnLeaveAnimationsFinished;

        [Header("Delayed Actions (from Editor)")]
        public List<SerializableDelayedAction> entryDelayedActions;
        public List<SerializableDelayedAction> leaveDelayedActions;

        [Header("Debug")]
        public RectTransform m_debugRectTransform;

        public bool Animating { get; private set; }
        private Coroutine l_allAnimCoroutine;

        private void Start()
        {
            if (enableAnimationsOnStart) PlayAnimations(AnimationType.ENTRY);
        }

        private void OnEnable()
        {
            if (entryAnimationsOnEnable) PlayAnimations(AnimationType.ENTRY);
        }

        private void OnDisable()
        {
            Animating = false;
            StopAllCoroutines();
        }

        public void StopAnims()
        {
            StopAllCoroutines();
            Animating = false;
        }

        public void SnapToEntryFinalState()
        {
            StopAllCoroutines();
            Animating = false;

            if (entryUiAnimationsList != null)
                for (int i = 0; i < entryUiAnimationsList.Count; i++)
                    entryUiAnimationsList[i].SetFinalTransforms(entryUiAnimationsList[i]);

            CurrentState = AnimationType.ENTRY;
        }

        public void PlayLeaveAnimations()
        {
            PlayAnimations(AnimationType.LEAVE);
        }

        public void PlayEnteryAnimations()
        {
            PlayAnimations(AnimationType.ENTRY);
        }

        public Coroutine PlayAnimations(AnimationType p_animationType, Action p_action = null)
        {
            List<DelayedAction> l_actions = null;

            if (p_action != null)
            {
                l_actions = new List<DelayedAction>
                {
                    new DelayedAction
                    {
                        action = p_action,
                        triggerPoint = DelayedAction.TriggerPoint.AfterFinishing,
                        delay = 0f
                    }
                };
            }

            return PlayAnimations(p_animationType, l_actions);
        }

        public Coroutine PlayAnimations(AnimationType p_animationType, List<DelayedAction> p_actionsToExecute)
        {
            if (gameObject.activeInHierarchy == false)
            {
                if (p_actionsToExecute != null)
                {
                    for (var l_i = 0; l_i < p_actionsToExecute.Count; l_i++)
                    {
                        p_actionsToExecute[l_i]?.action?.Invoke();
                    }
                }
                return null;
            }

            List<DelayedAction> allRuntimeActions = new List<DelayedAction>();
            List<SerializableDelayedAction> inspectorActions = p_animationType == AnimationType.ENTRY ? entryDelayedActions : leaveDelayedActions;

            if (inspectorActions != null)
            {
                foreach (var serializableAction in inspectorActions)
                {
                    if (serializableAction == null) continue;

                    Action runtimeAction = () => serializableAction.onExecute?.Invoke();
                    allRuntimeActions.Add(new DelayedAction
                    {
                        action = runtimeAction,
                        triggerPoint = (DelayedAction.TriggerPoint)serializableAction.triggerPoint,
                        delay = serializableAction.delay,
                        useUnscaledTime = serializableAction.useUnscaledTime,
                    });
                }
            }

            if (p_actionsToExecute != null)
            {
                allRuntimeActions.AddRange(p_actionsToExecute);
            }

            Animating = true;

            if (l_allAnimCoroutine != null) StopCoroutine(l_allAnimCoroutine);

            if (allRuntimeActions != null)
            {
                foreach (var delayedAction in allRuntimeActions)
                {
                    if (delayedAction.triggerPoint == DelayedAction.TriggerPoint.AtStart)
                    {
                        StartCoroutine(ExecuteDelayedAction(delayedAction));
                    }
                }
            }

            var listToPlay = p_animationType == AnimationType.ENTRY ? entryUiAnimationsList : leaveUiAnimationsList;
            for(int i = 0; i < listToPlay.Count; i++)
            {
                listToPlay[i].multiplyTime = multiplyTime;
                if (listToPlay[i].animCoroutine != null) StopCoroutine(listToPlay[i].animCoroutine);
                listToPlay[i].animCoroutine = StartCoroutine(listToPlay[i].AnimateUIElement(listToPlay[i]));
            }

            l_allAnimCoroutine = StartCoroutine(WaitAnims(p_animationType, allRuntimeActions));

            return l_allAnimCoroutine;
        }

        IEnumerator WaitAnims(AnimationType p_animationType, List<DelayedAction> p_actionsToExecute)
        {
            if (p_animationType == AnimationType.ENTRY) OnEntryAnimationsStarted?.Invoke(true);
            else if (p_animationType == AnimationType.LEAVE) OnLeaveAnimationsStarted?.Invoke(true);

            yield return null;

            var listToCheck = p_animationType == AnimationType.ENTRY ? entryUiAnimationsList : leaveUiAnimationsList;

            while (true)
            {
                bool allFinished = true;
                foreach (var anim in listToCheck)
                {
                    if (anim.animCoroutine != null)
                    {
                        allFinished = false;
                        break;
                    }
                }

                if (allFinished) break;

                yield return null;
            }

            if (p_animationType == AnimationType.ENTRY) OnEntryAnimationsFinished?.Invoke(true);
            else if (p_animationType == AnimationType.LEAVE) OnLeaveAnimationsFinished?.Invoke(true);

            CurrentState = p_animationType;

            yield return null;

            if (p_actionsToExecute != null)
            {
                foreach (var delayedAction in p_actionsToExecute)
                {
                    if (delayedAction.triggerPoint == DelayedAction.TriggerPoint.AfterFinishing)
                    {
                        StartCoroutine(ExecuteDelayedAction(delayedAction));
                    }
                }
            }

            Animating = false;
        }

        float l_timeCounter;
        private IEnumerator ExecuteDelayedAction(DelayedAction p_action)
        {
            if (p_action == null) yield break;

            if (p_action.delay > 0)
            {
                if (p_action.useUnscaledTime) yield return new WaitForSecondsRealtime(p_action.delay / multiplyTime);
                else yield return new WaitForSeconds(p_action.delay / multiplyTime);
            }

            p_action.action?.Invoke();
        }

        public void SetInitialTransforms()
        {
            for (int i = 0; i < entryUiAnimationsList.Count; i++)
            {
                entryUiAnimationsList[i].SetInitialTranforms(entryUiAnimationsList[i]);
            }
        }

        public void SetFinalTransforms()
        {
            for (int i = 0; i < leaveUiAnimationsList.Count; i++)
            {
                leaveUiAnimationsList[i].SetFinalTransforms(leaveUiAnimationsList[i]);
            }
        }
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(ObjectAnimationBehaviour))]
    public class ObjectAnimationBehaviourEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            ObjectAnimationBehaviour script = (ObjectAnimationBehaviour)target;

            DrawDefaultInspector();

            if (GUILayout.Button("Debug position"))
            {
                if (script.m_debugRectTransform != null)
                {
                    Debug.Log($"Element position " + Camera.main.ScreenToViewportPoint(script.m_debugRectTransform.transform.position));
                    Debug.Log($"Element localposition " + script.m_debugRectTransform.anchoredPosition);
                }
            }

            if (GUILayout.Button("Initial positions")) script.SetInitialTransforms();
            if (GUILayout.Button("Final positions")) script.SetFinalTransforms();

            if (Application.isPlaying)
            {
                if (GUILayout.Button("Debug entry animation"))
                {
                    script.PlayAnimations(ObjectAnimationBehaviour.AnimationType.ENTRY);
                }
                else if (GUILayout.Button("Debug leave animation"))
                {
                    script.PlayAnimations(ObjectAnimationBehaviour.AnimationType.LEAVE);
                }
            }
        }
    }
#endif
}
