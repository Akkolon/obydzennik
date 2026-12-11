using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using ETouch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace Obydzennik
{
    public readonly struct SwipeData
    {
        public SwipeData(Vector2 start, Vector2 end, float duration)
        {
            Start = start;
            End = end;
            Duration = duration;
        }

        public Vector2 Start { get; }
        public Vector2 End { get; }
        public float Duration { get; }
        public Vector2 Delta => End - Start;
        public float Speed => Delta.magnitude / Mathf.Max(Duration, 0.0001f);
    }

    public sealed class InputService : MonoBehaviour
    {
        private const float ReferenceHeight = 1920f;

        private readonly List<RaycastResult> uiHits = new();
        private Finger active;
        private Vector2 startPosition;
        private float startTime;
        private bool ignoreActive;

        public static InputService Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        public event Action<Vector2> AnyFingerDown;
        public event Action<Vector2> PointerDown;
        public event Action<Vector2> PointerMoved;
        public event Action<Vector2> PointerUp;
        public event Action<Vector2> Tapped;
        public event Action<SwipeData> Swiped;

        public float TapMaxDistance { get; set; } = 30f;
        public float TapMaxDuration { get; set; } = 0.3f;
        public float SwipeMinDistance { get; set; } = 80f;
        public bool Locked { get; set; }

        private float Scale => Screen.height / ReferenceHeight;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Create()
        {
            if (Instance != null) return;
            var go = new GameObject("[InputService]");
            DontDestroyOnLoad(go);
            go.AddComponent<InputService>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
#if UNITY_EDITOR
            TouchSimulation.Enable();
#endif
            ETouch.onFingerDown += OnFingerDown;
            ETouch.onFingerMove += OnFingerMove;
            ETouch.onFingerUp += OnFingerUp;
        }

        private void OnDisable()
        {
            ETouch.onFingerDown -= OnFingerDown;
            ETouch.onFingerMove -= OnFingerMove;
            ETouch.onFingerUp -= OnFingerUp;
#if UNITY_EDITOR
            TouchSimulation.Disable();
#endif
            EnhancedTouchSupport.Disable();
        }

        private void OnFingerDown(Finger finger)
        {
            var position = finger.screenPosition;
            var blocked = Locked || GamePause.IsPaused || IsOverUI(position);
            if (!blocked) AnyFingerDown?.Invoke(position);
            if (active != null) return;
            active = finger;
            startPosition = position;
            startTime = Time.unscaledTime;
            ignoreActive = blocked;
            if (!ignoreActive) PointerDown?.Invoke(position);
        }

        private void OnFingerMove(Finger finger)
        {
            if (finger != active || ignoreActive || GamePause.IsPaused) return;
            PointerMoved?.Invoke(finger.screenPosition);
        }

        private void OnFingerUp(Finger finger)
        {
            if (finger != active) return;
            active = null;
            if (ignoreActive) return;
            var end = finger.screenPosition;
            var duration = Time.unscaledTime - startTime;
            var distance = (end - startPosition).magnitude / Scale;
            PointerUp?.Invoke(end);
            if (distance <= TapMaxDistance && duration <= TapMaxDuration) Tapped?.Invoke(end);
            else if (distance >= SwipeMinDistance) Swiped?.Invoke(new SwipeData(startPosition, end, duration));
        }

        private bool IsOverUI(Vector2 position)
        {
            var system = EventSystem.current;
            if (system == null) return false;
            uiHits.Clear();
            system.RaycastAll(new PointerEventData(system) { position = position }, uiHits);
            return uiHits.Count > 0;
        }
    }
}
