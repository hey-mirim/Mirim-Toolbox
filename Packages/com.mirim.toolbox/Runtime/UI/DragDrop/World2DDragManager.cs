using Mirim.Toolbox.Core;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Mirim.Toolbox.UI
{
    public class World2DDragManager : Singleton<World2DDragManager>
    {
        [SerializeField] private LayerMask m_draggableLayer = ~0;
        [SerializeField] private LayerMask m_dropZoneLayer = ~0;
        [SerializeField] private Camera m_camera;
        [SerializeField] private bool m_verboseLogs;

        public static event Action<World2DDraggable> OnAnyDragStarted;
        public static event Action<World2DDraggable> OnAnyDragEnded;

        public static bool VerboseLogs => m_verboseLogsEnabled;

        public static bool IsDragging => Instance != null && Instance.m_current != null;

        public static bool BlocksWorldClick
        {
            get
            {
                if (Instance == null) return false;
                if (Instance.m_current != null) return true;
                if (Mouse.current == null) return false;

                return Instance.FindAtPosition<World2DDraggable>(Instance.GetPointerWorldPosition(), Instance.m_draggableLayer) != null;
            }
        }

        private static bool m_verboseLogsEnabled;

        private World2DDraggable m_current;
        private readonly Collider2D[] m_hits = new Collider2D[16];
        private InputAction m_pressAction;
        private Coroutine m_dragRoutine;

        private Camera ActiveCamera => m_camera != null ? m_camera : Camera.main;

        private void OnEnable()
        {
            m_verboseLogsEnabled = m_verboseLogs;
            m_pressAction ??= new InputAction("World2DDragPress", InputActionType.Button, "<Mouse>/leftButton");
            m_pressAction.started += HandleOnPressStarted;
            m_pressAction.canceled += HandleOnPressCanceled;
            m_pressAction.Enable();
        }

        private void OnDisable()
        {
            m_pressAction.started -= HandleOnPressStarted;
            m_pressAction.canceled -= HandleOnPressCanceled;
            m_pressAction.Disable();
            if (m_current != null) CancelDrag();
        }

        protected override void OnDestroy()
        {
            m_verboseLogsEnabled = false;
            m_pressAction?.Dispose();
            base.OnDestroy();
        }

        private void HandleOnPressStarted(InputAction.CallbackContext p_context)
        {
            if (m_current == null) TryBeginDrag();
        }

        private void HandleOnPressCanceled(InputAction.CallbackContext p_context)
        {
            if (m_current != null) EndDrag();
        }

        private IEnumerator FollowPointerRoutine()
        {
            while (m_current != null)
            {
                m_current.MoveTo(GetPointerWorldPosition());
                yield return null;
            }

            m_dragRoutine = null;
        }

        private void TryBeginDrag()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            Vector3 l_world = GetPointerWorldPosition();
            World2DDraggable l_draggable = FindAtPosition<World2DDraggable>(l_world, m_draggableLayer);

            if (l_draggable == null)
            {
                if (m_verboseLogsEnabled) Debug.Log($"[World2DDragManager] Click at {l_world} hit no World2DDraggable on layer mask {m_draggableLayer.value}.");
                return;
            }

            if (!l_draggable.Interactable)
            {
                if (m_verboseLogsEnabled) Debug.Log($"[World2DDragManager] Hit {l_draggable.name} but it is not Interactable.");
                return;
            }

            m_current = l_draggable;
            m_current.BeginDrag(l_world);
            m_dragRoutine = StartCoroutine(FollowPointerRoutine());
            OnAnyDragStarted?.Invoke(m_current);
            if (m_verboseLogsEnabled) Debug.Log($"[World2DDragManager] Began dragging {l_draggable.name}.");
        }

        private void CancelDrag()
        {
            World2DDraggable l_dragged = m_current;
            m_current = null;
            StopFollowingPointer();

            l_dragged.EndDrag(null);
            OnAnyDragEnded?.Invoke(l_dragged);
        }

        private void StopFollowingPointer()
        {
            if (m_dragRoutine == null) return;

            StopCoroutine(m_dragRoutine);
            m_dragRoutine = null;
        }

        private void EndDrag()
        {
            World2DDraggable l_dragged = m_current;
            m_current = null;
            StopFollowingPointer();

            Vector3 l_world = GetPointerWorldPosition();
            World2DDropZone l_zone = FindAtPosition<World2DDropZone>(l_world, m_dropZoneLayer);

            if (l_zone == null)
            {
                if (m_verboseLogsEnabled)
                {
                    Debug.Log($"[World2DDragManager] Dropped {l_dragged.name} at {l_world} but found no World2DDropZone on layer mask {m_dropZoneLayer.value}.");
                    LogAllDropZonesForDiagnosis(l_world);
                }
            }
            else if (!l_zone.CanAccept(l_dragged))
            {
                if (m_verboseLogsEnabled) Debug.Log($"[World2DDragManager] Zone {l_zone.name} rejected {l_dragged.name} (CanAccept returned false).");
                l_zone.NotifyRejected(l_dragged);
                l_zone = null;
            }

            if (l_zone != null)
            {
                l_zone.Adopt(l_dragged);
                if (m_verboseLogsEnabled) Debug.Log($"[World2DDragManager] Zone {l_zone.name} accepted {l_dragged.name}.");
            }

            l_dragged.EndDrag(l_zone);
            OnAnyDragEnded?.Invoke(l_dragged);
        }

        private T FindAtPosition<T>(Vector3 p_worldPosition, LayerMask p_layerMask) where T : Component
        {
            ContactFilter2D l_filter = new() { useTriggers = true };
            l_filter.SetLayerMask(p_layerMask);
            l_filter.useLayerMask = true;

            int l_count = Physics2D.OverlapPoint(p_worldPosition, l_filter, m_hits);

            T l_best = null;
            int l_bestSorting = int.MinValue;

            for (int i = 0; i < l_count; i++)
            {
                T l_candidate = m_hits[i].GetComponentInParent<T>();
                if (l_candidate == null) continue;

                Renderer l_renderer = l_candidate.GetComponentInChildren<Renderer>();
                int l_sorting = l_renderer != null ? l_renderer.sortingOrder : 0;

                if (l_best != null && l_sorting <= l_bestSorting) continue;

                l_best = l_candidate;
                l_bestSorting = l_sorting;
            }

            return l_best;
        }

        private void LogAllDropZonesForDiagnosis(Vector3 p_dropWorldPosition)
        {
            if (World2DDropZone.AllZones.Count == 0)
            {
                Debug.LogWarning("[World2DDragManager] Diagnosis: no World2DDropZone has been initialized.");
                return;
            }

            foreach (World2DDropZone l_zone in World2DDropZone.AllZones)
            {
                Collider2D l_collider = l_zone.GetComponent<Collider2D>();
                float l_distance = l_collider != null ? Vector2.Distance(l_collider.bounds.center, p_dropWorldPosition) : -1f;

                Debug.LogWarning($"[World2DDragManager] Diagnosis: found '{l_zone.name}' - activeInHierarchy={l_zone.gameObject.activeInHierarchy}, activeSelf={l_zone.gameObject.activeSelf}, layer={LayerMask.LayerToName(l_zone.gameObject.layer)}, hasCollider2D={l_collider != null}, colliderEnabled={l_collider != null && l_collider.enabled}, distanceFromDrop={l_distance}.");
            }
        }

        private Vector3 GetPointerWorldPosition()
        {
            Camera l_camera = ActiveCamera;
            if (l_camera == null || Mouse.current == null) return Vector3.zero;

            Vector2 l_screen = Mouse.current.position.ReadValue();
            return l_camera.ScreenToWorldPoint(new Vector3(l_screen.x, l_screen.y, -l_camera.transform.position.z));
        }
    }
}
