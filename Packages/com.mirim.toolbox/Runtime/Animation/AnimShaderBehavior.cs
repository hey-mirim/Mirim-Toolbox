using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace Mirim.Toolbox.Animation
{
    [Serializable]
    public class ShaderElement
    {
        [Header("General")]
        public bool useUnscaledTime = false;
        public bool useCapFPS = false;
        [ShowIf("useCapFPS")][AllowNesting] public float fps = 30;

        public bool isLocal;
        [ShowIf("isLocal")][AllowNesting] public Renderer element;
        [ShowIf("isLocal")][AllowNesting] public Image imageElement;
        [ShowIf("isLocal")][AllowNesting] public Image[] imageElementsToCopyAnim;
        [ShowIf("isLocal")][AllowNesting] public int selectMaterial = 0;
        public string shaderVariable;

        [Header("Float")]
        public bool useFloat = true;
        [ShowIf("useFloat")][AllowNesting] public float startFloat;
        [ShowIf("useFloat")][AllowNesting] public float endFloat;
        [ShowIf("useFloat")][AllowNesting] public bool setInitialFloat;
        [ShowIf("useFloat")][AllowNesting] public bool useRandTime;
        [HideIf("useRandTime"), ShowIf("useFloat")][AllowNesting] public float floatAnimationTime;
        [ShowIf(EConditionOperator.And, new string[] { "useFloat", "useRandTime" })][AllowNesting] public Vector2 floatMinMaxAnimationTime;
        [ShowIf("useFloat")][AllowNesting] public AnimationCurve floatAnimationCurve;
        [ShowIf("useFloat")][AllowNesting] public float floatDelayTime;

        [Header("Vector 4")]
        public bool useVector = false;
        [ShowIf("useVector")][AllowNesting] public Vector4 startVector4;
        [ShowIf("useVector")][AllowNesting] public Vector4 endVector4;
        [ShowIf("useVector")][AllowNesting] public bool modifyVectorX, modifyVectorY, modifyVectorZ, modifyVectorW;
        [ShowIf("useVector")][AllowNesting] public float Vector4AnimationTime;
        [ShowIf("useVector")][AllowNesting] public AnimationCurve Vector4AnimationCurve;
        [ShowIf("useVector")][AllowNesting] public float Vector4DelayTime;

        public Coroutine animCoroutine;

        bool l_usesCurve = false;
        float l_timeCounter = 0;
        Vector4 l_tempCurrentVector, l_tempVector;
        float l_floatDuration;
        public IEnumerator AnimateUIElement(ShaderElement p_uiAnimation)
        {
            if (isLocal
                && (p_uiAnimation.element == null
                    && p_uiAnimation.imageElement == null)) yield break;

            float l_floatTimeCounter = 0;
            bool l_isFloatComplete = !useFloat;

            float l_vector4TimeCounter = 0;
            bool l_isVector4Complete = !useVector;
            l_tempCurrentVector = l_tempVector = Vector4.zero;

            float l_initialFloat = p_uiAnimation.startFloat;
            if (setInitialFloat)
            {
                if (isLocal)
                {
                    if (p_uiAnimation.element != null) l_initialFloat = element.materials[selectMaterial].GetFloat(shaderVariable);
                    else if(p_uiAnimation.imageElement != null) l_initialFloat = imageElement.material.GetFloat(shaderVariable);
                }
                else l_initialFloat = Shader.GetGlobalFloat(shaderVariable);
            }

            l_timeCounter = 0;

            if (isLocal)
            {
                if (p_uiAnimation.element != null)
                {

                    if (useFloat) element.materials[selectMaterial].SetFloat(shaderVariable, l_initialFloat);
                    if (useVector)
                    {
                        l_tempVector = l_tempCurrentVector = element.materials[selectMaterial].GetVector(shaderVariable);
                        if (modifyVectorX) l_tempVector.x = p_uiAnimation.startVector4.x;
                        if (modifyVectorY) l_tempVector.y = p_uiAnimation.startVector4.y;
                        if (modifyVectorZ) l_tempVector.z = p_uiAnimation.startVector4.z;
                        if (modifyVectorW) l_tempVector.w = p_uiAnimation.startVector4.w;
                        element.materials[selectMaterial].SetVector(shaderVariable, l_tempVector);
                    }
                }
                if (p_uiAnimation.imageElement != null)
                {
                    if (useFloat)
                    {
                        imageElement.material.SetFloat(shaderVariable, l_initialFloat);
                        for(int i = 0; i < imageElementsToCopyAnim.Length; i++) imageElementsToCopyAnim[i].material.SetFloat(shaderVariable, l_initialFloat);
                    }
                    if (useVector)
                    {
                        l_tempVector = l_tempCurrentVector = imageElement.material.GetVector(shaderVariable);
                        if (modifyVectorX) l_tempVector.x = p_uiAnimation.startVector4.x;
                        if (modifyVectorY) l_tempVector.y = p_uiAnimation.startVector4.y;
                        if (modifyVectorZ) l_tempVector.z = p_uiAnimation.startVector4.z;
                        if (modifyVectorW) l_tempVector.w = p_uiAnimation.startVector4.w;

                        imageElement.material.SetVector(shaderVariable, l_tempVector);
                        for (int i = 0; i < imageElementsToCopyAnim.Length; i++) imageElementsToCopyAnim[i].material.SetFloat(shaderVariable, l_initialFloat);
                    }
                }
            }
            else
            {
                if (useFloat) Shader.SetGlobalFloat(shaderVariable, l_initialFloat);
                if (useVector)
                {
                    l_tempVector = l_tempCurrentVector = Shader.GetGlobalVector(shaderVariable);
                    if (!modifyVectorX) l_tempVector.x = p_uiAnimation.startVector4.x;
                    if (!modifyVectorY) l_tempVector.y = p_uiAnimation.startVector4.y;
                    if (!modifyVectorZ) l_tempVector.z = p_uiAnimation.startVector4.z;
                    if (!modifyVectorW) l_tempVector.w = p_uiAnimation.startVector4.w;
                    Shader.SetGlobalVector(shaderVariable, l_tempVector);
                }
            }

            l_floatDuration = p_uiAnimation.useRandTime ? UnityEngine.Random.Range(p_uiAnimation.floatMinMaxAnimationTime.x, p_uiAnimation.floatMinMaxAnimationTime.y) : p_uiAnimation.floatAnimationTime;

            while (!l_isFloatComplete
                    || !l_isVector4Complete)
            {
                if (!l_isFloatComplete)
                {
                    if (l_timeCounter >= p_uiAnimation.floatDelayTime)
                    {
                        l_floatTimeCounter = l_timeCounter - p_uiAnimation.floatDelayTime;
                        if (useCapFPS) l_floatTimeCounter = (float)Mathf.Floor(l_floatTimeCounter * fps) / fps;
                        l_usesCurve = p_uiAnimation.floatAnimationCurve.length > 0;

                        if (l_usesCurve)
                        {
                            if (isLocal)
                            {
                                if (p_uiAnimation.element != null) element.materials[selectMaterial].SetFloat(shaderVariable, Mathf.LerpUnclamped(l_initialFloat, p_uiAnimation.endFloat, p_uiAnimation.floatAnimationCurve.Evaluate(l_floatTimeCounter / l_floatDuration)));
                                if (p_uiAnimation.imageElement != null)
                                {
                                    imageElement.material.SetFloat(shaderVariable, Mathf.LerpUnclamped(l_initialFloat, p_uiAnimation.endFloat, p_uiAnimation.floatAnimationCurve.Evaluate(l_floatTimeCounter / l_floatDuration)));
                                    for (int i = 0; i < imageElementsToCopyAnim.Length; i++) imageElementsToCopyAnim[i].material.SetFloat(shaderVariable, Mathf.LerpUnclamped(l_initialFloat, p_uiAnimation.endFloat, p_uiAnimation.floatAnimationCurve.Evaluate(l_floatTimeCounter / l_floatDuration)));
                                }
                            }
                            else Shader.SetGlobalFloat(shaderVariable, Mathf.LerpUnclamped(l_initialFloat, p_uiAnimation.endFloat, p_uiAnimation.floatAnimationCurve.Evaluate(l_floatTimeCounter / l_floatDuration)));
                        }
                        else
                        {
                            if (isLocal)
                            {
                                if (p_uiAnimation.element != null) element.materials[selectMaterial].SetFloat(shaderVariable, Mathf.LerpUnclamped(l_initialFloat, p_uiAnimation.endFloat, l_floatTimeCounter / l_floatDuration));
                                if (p_uiAnimation.imageElement != null)
                                {
                                    imageElement.material.SetFloat(shaderVariable, Mathf.LerpUnclamped(l_initialFloat, p_uiAnimation.endFloat, l_floatTimeCounter / l_floatDuration));
                                    for (int i = 0; i < imageElementsToCopyAnim.Length; i++) imageElementsToCopyAnim[i].material.SetFloat(shaderVariable, Mathf.LerpUnclamped(l_initialFloat, p_uiAnimation.endFloat, l_floatTimeCounter / l_floatDuration));
                                }
                            }
                            else Shader.SetGlobalFloat(shaderVariable, Mathf.LerpUnclamped(l_initialFloat, p_uiAnimation.endFloat, l_floatTimeCounter / l_floatDuration));
                        }

                        if (l_floatTimeCounter / l_floatDuration >= 1)
                        {
                            if (isLocal)
                            {
                                if (p_uiAnimation.element != null) element.materials[selectMaterial].SetFloat(shaderVariable, p_uiAnimation.endFloat);
                                if (p_uiAnimation.imageElement != null)
                                {
                                    imageElement.material.SetFloat(shaderVariable, p_uiAnimation.endFloat);
                                    for (int i = 0; i < imageElementsToCopyAnim.Length; i++) imageElementsToCopyAnim[i].material.SetFloat(shaderVariable, p_uiAnimation.endFloat);
                                }
                            }
                            else Shader.SetGlobalFloat(shaderVariable, p_uiAnimation.endFloat);

                            l_isFloatComplete = true;
                        }
                    }
                }

                if (!l_isVector4Complete)
                {
                    if (l_timeCounter >= p_uiAnimation.Vector4DelayTime)
                    {
                        l_vector4TimeCounter = l_timeCounter - p_uiAnimation.Vector4DelayTime;
                        if (useCapFPS) l_vector4TimeCounter = (float)Mathf.Floor(l_vector4TimeCounter * fps) / fps;
                        l_usesCurve = p_uiAnimation.Vector4AnimationCurve.length > 0;

                        if (l_usesCurve)
                        {
                            if (p_uiAnimation.element != null) l_tempCurrentVector = element.materials[selectMaterial].GetVector(shaderVariable);
                            if (p_uiAnimation.imageElement != null) l_tempCurrentVector = imageElement.material.GetVector(shaderVariable);

                            l_tempVector = Vector4.LerpUnclamped(p_uiAnimation.startVector4, p_uiAnimation.endVector4, p_uiAnimation.Vector4AnimationCurve.Evaluate(l_vector4TimeCounter / p_uiAnimation.Vector4AnimationTime));

                            if (!modifyVectorX) l_tempVector.x = l_tempCurrentVector.x;
                            if (!modifyVectorY) l_tempVector.y = l_tempCurrentVector.y;
                            if (!modifyVectorZ) l_tempVector.z = l_tempCurrentVector.z;
                            if (!modifyVectorW) l_tempVector.w = l_tempCurrentVector.w;

                            if (isLocal)
                            {
                                if (p_uiAnimation.element != null) element.materials[selectMaterial].SetVector(shaderVariable, l_tempVector);
                                if (p_uiAnimation.imageElement != null)
                                {
                                    imageElement.material.SetVector(shaderVariable, l_tempVector);
                                    for (int i = 0; i < imageElementsToCopyAnim.Length; i++) imageElementsToCopyAnim[i].material.SetVector(shaderVariable, l_tempVector);
                                }
                            }
                            else Shader.SetGlobalVector(shaderVariable, l_tempVector);
                        }
                        else
                        {
                            if (p_uiAnimation.element != null) l_tempCurrentVector = element.materials[selectMaterial].GetVector(shaderVariable);
                            if (p_uiAnimation.imageElement != null) l_tempCurrentVector = imageElement.material.GetVector(shaderVariable);

                            l_tempVector = Vector4.LerpUnclamped(p_uiAnimation.startVector4, p_uiAnimation.endVector4, l_vector4TimeCounter / p_uiAnimation.Vector4AnimationTime);

                            if (!modifyVectorX) l_tempVector.x = l_tempCurrentVector.x;
                            if (!modifyVectorY) l_tempVector.y = l_tempCurrentVector.y;
                            if (!modifyVectorZ) l_tempVector.z = l_tempCurrentVector.z;
                            if (!modifyVectorW) l_tempVector.w = l_tempCurrentVector.w;

                            if (isLocal)
                            {
                                if (p_uiAnimation.element != null) element.materials[selectMaterial].SetVector(shaderVariable, l_tempVector);
                                if (p_uiAnimation.imageElement != null)
                                {
                                    imageElement.material.SetVector(shaderVariable, l_tempVector);
                                    for (int i = 0; i < imageElementsToCopyAnim.Length; i++) imageElementsToCopyAnim[i].material.SetVector(shaderVariable, l_tempVector);
                                }
                            }
                            else Shader.SetGlobalVector(shaderVariable, l_tempVector);
                        }

                        if (l_vector4TimeCounter / p_uiAnimation.Vector4AnimationTime >= 1)
                        {
                            if (p_uiAnimation.element != null) l_tempCurrentVector = element.materials[selectMaterial].GetVector(shaderVariable);
                            if (p_uiAnimation.imageElement != null) l_tempCurrentVector = imageElement.material.GetVector(shaderVariable);

                            if (!l_usesCurve) l_tempVector = p_uiAnimation.endVector4;
                            else l_tempVector = Vector4.LerpUnclamped(p_uiAnimation.startVector4, p_uiAnimation.endVector4, p_uiAnimation.Vector4AnimationCurve.Evaluate(1f));

                            if (!modifyVectorX) l_tempVector.x = l_tempCurrentVector.x;
                            if (!modifyVectorY) l_tempVector.y = l_tempCurrentVector.y;
                            if (!modifyVectorZ) l_tempVector.z = l_tempCurrentVector.z;
                            if (!modifyVectorW) l_tempVector.w = l_tempCurrentVector.w;

                            if (isLocal)
                            {
                                if (p_uiAnimation.element != null) element.materials[selectMaterial].SetVector(shaderVariable, l_tempVector);
                                if (p_uiAnimation.imageElement != null)
                                {
                                    imageElement.material.SetVector(shaderVariable, l_tempVector);
                                    for (int i = 0; i < imageElementsToCopyAnim.Length; i++) imageElementsToCopyAnim[i].material.SetVector(shaderVariable, l_tempVector);
                                }
                            }
                            else Shader.SetGlobalVector(shaderVariable, l_tempVector);

                            l_isVector4Complete = true;
                        }
                    }
                }

                if (!useUnscaledTime) l_timeCounter += Time.deltaTime;
                else l_timeCounter += Time.unscaledDeltaTime;

                yield return null;
            }

            animCoroutine = null;
        }

#if UNITY_EDITOR
        public void DEBUGSetToInitialValues(ShaderElement p_uiAnimation)
        {
            if (isLocal
                && (p_uiAnimation.element == null
                && p_uiAnimation.imageElement == null)) return;

            l_tempCurrentVector = l_tempVector = Vector4.zero;
            l_timeCounter = 0;

            if (isLocal)
            {
                if (p_uiAnimation.element != null)
                {
                    if (useFloat) element.sharedMaterial.SetFloat(shaderVariable, p_uiAnimation.startFloat);
                    if (useVector)
                    {
                        l_tempVector = l_tempCurrentVector = element.sharedMaterial.GetVector(shaderVariable);
                        if (modifyVectorX) l_tempVector.x = p_uiAnimation.startVector4.x;
                        if (modifyVectorY) l_tempVector.y = p_uiAnimation.startVector4.y;
                        if (modifyVectorZ) l_tempVector.z = p_uiAnimation.startVector4.z;
                        if (modifyVectorW) l_tempVector.w = p_uiAnimation.startVector4.w;
                        element.sharedMaterial.SetVector(shaderVariable, l_tempVector);
                    }
                }
                if (p_uiAnimation.imageElement != null)
                {
                    if (useFloat)
                    {
                        imageElement.material.SetFloat(shaderVariable, p_uiAnimation.startFloat);
                        for (int i = 0; i < imageElementsToCopyAnim.Length; i++) imageElementsToCopyAnim[i].material.SetFloat(shaderVariable, p_uiAnimation.startFloat);
                    }
                    if (useVector)
                    {
                        l_tempVector = l_tempCurrentVector = imageElement.material.GetVector(shaderVariable);
                        if (modifyVectorX) l_tempVector.x = p_uiAnimation.startVector4.x;
                        if (modifyVectorY) l_tempVector.y = p_uiAnimation.startVector4.y;
                        if (modifyVectorZ) l_tempVector.z = p_uiAnimation.startVector4.z;
                        if (modifyVectorW) l_tempVector.w = p_uiAnimation.startVector4.w;

                        imageElement.material.SetVector(shaderVariable, l_tempVector);
                        for (int i = 0; i < imageElementsToCopyAnim.Length; i++) imageElementsToCopyAnim[i].material.SetVector(shaderVariable, l_tempVector);
                    }
                }
            }
            else
            {
                if (useFloat) Shader.SetGlobalFloat(shaderVariable, p_uiAnimation.startFloat);
                if (useVector)
                {
                    l_tempVector = l_tempCurrentVector = Shader.GetGlobalVector(shaderVariable);
                    if (!modifyVectorX) l_tempVector.x = p_uiAnimation.startVector4.x;
                    if (!modifyVectorY) l_tempVector.y = p_uiAnimation.startVector4.y;
                    if (!modifyVectorZ) l_tempVector.z = p_uiAnimation.startVector4.z;
                    if (!modifyVectorW) l_tempVector.w = p_uiAnimation.startVector4.w;
                    Shader.SetGlobalVector(shaderVariable, l_tempVector);
                }
            }
        }
#endif
    }

    public enum ShaderAnimationType { ENTRY, LEAVE }

    public class AnimShaderBehavior : MonoBehaviour
    {
        public ShaderAnimationType currentState;

        public bool playEntryAnimationsOnStart;
        public bool playLeaveAnimationsOnEnable;
        public List<ShaderElement> entryShaderAnimationsList;
        public List<ShaderElement> leaveShaderAnimationsList;

        [Header("Actions")]
        public UnityEvent<bool> OnEntryAnimationsStarted;
        public UnityEvent<bool> OnEntryAnimationsFinished;
        public UnityEvent<bool> OnLeaveAnimationsStarted;
        public UnityEvent<bool> OnLeaveAnimationsFinished;

        public bool GetIsPlaying { get => l_allAnimCoroutine != null; }

        private readonly List<Image> m_instancedImages = new();
        private readonly List<Material> m_instancedMaterials = new();

        private void Awake()
        {
            InstanceImageMaterials(entryShaderAnimationsList);
            InstanceImageMaterials(leaveShaderAnimationsList);
        }

        private void OnDestroy()
        {
            for (int i = 0; i < m_instancedMaterials.Count; i++)
            {
                Destroy(m_instancedMaterials[i]);
            }

            m_instancedMaterials.Clear();
            m_instancedImages.Clear();
        }

        private void InstanceImageMaterials(List<ShaderElement> p_elements)
        {
            if (p_elements == null) return;

            for (int i = 0; i < p_elements.Count; i++)
            {
                if (!p_elements[i].isLocal) continue;

                InstanceImageMaterial(p_elements[i].imageElement);
                if (p_elements[i].imageElementsToCopyAnim == null) continue;

                for (int j = 0; j < p_elements[i].imageElementsToCopyAnim.Length; j++)
                {
                    InstanceImageMaterial(p_elements[i].imageElementsToCopyAnim[j]);
                }
            }
        }

        private void InstanceImageMaterial(Image p_image)
        {
            if (p_image == null || m_instancedImages.Contains(p_image) || p_image.material == p_image.defaultMaterial) return;

            Material l_instance = new(p_image.material);
            p_image.material = l_instance;
            m_instancedImages.Add(p_image);
            m_instancedMaterials.Add(l_instance);
        }

        private void Start()
        {
            if (playEntryAnimationsOnStart) PlayAnimations(ShaderAnimationType.ENTRY);
        }

        private void OnEnable()
        {
            if (playLeaveAnimationsOnEnable) PlayAnimations(ShaderAnimationType.LEAVE);
        }

        public void PlayLeaveAnimations(Action p_action = null)
        {
            PlayAnimations(ShaderAnimationType.LEAVE, p_action);
        }
        public void PlayLeaveAnimations()
        {
            PlayAnimations(ShaderAnimationType.LEAVE);
        }

        public void PlayEnteryAnimations(Action p_action = null)
        {
            PlayAnimations(ShaderAnimationType.ENTRY, p_action);
        }
        public void PlayEnteryAnimations()
        {
            PlayAnimations(ShaderAnimationType.ENTRY);
        }

#if UNITY_EDITOR
        public void DEBUGSetToInitialValuesEntry()
        {
            if (Application.isPlaying) return;

            for (int i = 0; i < entryShaderAnimationsList.Count; i++)
            {
                entryShaderAnimationsList[i].DEBUGSetToInitialValues(entryShaderAnimationsList[i]);
            }
        }

        public void DEBUGSetToInitialValuesLeave()
        {
            if (Application.isPlaying) return;

            for (int i = 0; i < leaveShaderAnimationsList.Count; i++)
            {
                leaveShaderAnimationsList[i].DEBUGSetToInitialValues(entryShaderAnimationsList[i]);
            }
        }
#endif

        Coroutine l_allAnimCoroutine;
        public void PlayAnimations(ShaderAnimationType p_uiAnimationType, Action p_action = null)
        {
            if (!gameObject.activeInHierarchy) return;

            if (l_allAnimCoroutine != null) StopCoroutine(l_allAnimCoroutine);

            if (p_uiAnimationType.Equals(ShaderAnimationType.ENTRY))
            {
                for (int i = 0; i < entryShaderAnimationsList.Count; i++)
                {
                    if (entryShaderAnimationsList[i].animCoroutine != null) StopCoroutine(entryShaderAnimationsList[i].animCoroutine);
                    entryShaderAnimationsList[i].animCoroutine = StartCoroutine(entryShaderAnimationsList[i].AnimateUIElement(entryShaderAnimationsList[i]));
                }
            }
            else
            {
                for (int i = 0; i < leaveShaderAnimationsList.Count; i++)
                {
                    if (leaveShaderAnimationsList[i].animCoroutine != null) StopCoroutine(leaveShaderAnimationsList[i].animCoroutine);
                    leaveShaderAnimationsList[i].animCoroutine = StartCoroutine(leaveShaderAnimationsList[i].AnimateUIElement(leaveShaderAnimationsList[i]));
                }
            }

            l_allAnimCoroutine = StartCoroutine(WaitAnims(p_uiAnimationType, p_action));
            currentState = p_uiAnimationType;
        }

        IEnumerator WaitAnims(ShaderAnimationType p_uiAnimationType, Action p_action)
        {
            if (p_uiAnimationType == ShaderAnimationType.ENTRY) OnEntryAnimationsStarted?.Invoke(true);
            else if (p_uiAnimationType == ShaderAnimationType.LEAVE) OnLeaveAnimationsStarted?.Invoke(true);

            yield return null;

            bool l_allFinished = true;

            do
            {
                l_allFinished = true;

                if (p_uiAnimationType.Equals(ShaderAnimationType.ENTRY))
                {
                    for (int i = 0; i < entryShaderAnimationsList.Count; i++)
                    {
                        if (entryShaderAnimationsList[i].animCoroutine != null)
                        {
                            l_allFinished = false;
                            break;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < leaveShaderAnimationsList.Count; i++)
                    {
                        if (leaveShaderAnimationsList[i].animCoroutine != null)
                        {
                            l_allFinished = false;
                            break;
                        }
                    }
                }

                yield return null;
            }
            while (!l_allFinished);

            if (p_uiAnimationType == ShaderAnimationType.ENTRY) OnEntryAnimationsFinished?.Invoke(true);
            else if (p_uiAnimationType == ShaderAnimationType.LEAVE) OnLeaveAnimationsFinished?.Invoke(true);

            if (p_action != null) p_action?.Invoke();
        }

    }

#if UNITY_EDITOR
    [CustomEditor(typeof(AnimShaderBehavior))]
    public class AnimShaderBehaviorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            AnimShaderBehavior script = (AnimShaderBehavior)target;

            DrawDefaultInspector();

            if (Application.isPlaying)
            {
                if (GUILayout.Button("Debug entry animation"))
                {
                    script.PlayAnimations(ShaderAnimationType.ENTRY);
                }
                else if (GUILayout.Button("Debug leave animation"))
                {
                    script.PlayAnimations(ShaderAnimationType.LEAVE);
                }
            }
            else
            {
                if (GUILayout.Button("Debug set to initial values Entry"))
                {
                    script.DEBUGSetToInitialValuesEntry();
                }

                if (GUILayout.Button("Debug set to initial values Leave"))
                {
                    script.DEBUGSetToInitialValuesLeave();
                }
            }
        }
    }
#endif
}
