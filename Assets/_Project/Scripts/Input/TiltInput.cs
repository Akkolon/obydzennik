using UnityEngine;
using UnityEngine.InputSystem;

namespace Obydzennik
{
    public sealed class TiltInput : MonoBehaviour
    {
        public enum Source
        {
            Sensor,
            Swipe,
            Keyboard
        }

        [SerializeField, Min(0.1f)] private float smoothing = 12f;
        [SerializeField, Min(1f)] private float maxAngle = 45f;
        [SerializeField] private bool invertSensor;
        [SerializeField] private float keyboardSpeed = 60f;
        [SerializeField, Min(1f)] private float swipeSensitivity = 120f;
        [SerializeField] private bool preferSwipeInEditor;

        private float neutral;
        private float keyboardAngle;
        private float swipeAngle;
        private float lastX;
        private bool dragging;

        public float Angle { get; private set; }
        public Source ActiveSource { get; private set; }

        public static bool SensorAvailable => Accelerometer.current != null;

        private void OnEnable()
        {
            ActiveSource = ResolveSource();
            if (ActiveSource == Source.Sensor) InputSystem.EnableDevice(Accelerometer.current);

            var input = InputService.Instance;
            input.PointerDown += OnPointerDown;
            input.PointerMoved += OnPointerMoved;
            input.PointerUp += OnPointerUp;
            Calibrate();
        }

        private void OnDisable()
        {
            if (ActiveSource == Source.Sensor && Accelerometer.current != null) InputSystem.DisableDevice(Accelerometer.current);
            dragging = false;
            if (!InputService.HasInstance) return;
            var input = InputService.Instance;
            input.PointerDown -= OnPointerDown;
            input.PointerMoved -= OnPointerMoved;
            input.PointerUp -= OnPointerUp;
        }

        public void Calibrate()
        {
            neutral = ActiveSource == Source.Sensor ? ReadSensor() : 0f;
            keyboardAngle = 0f;
            swipeAngle = 0f;
            Angle = 0f;
        }

        public void ResetManual()
        {
            keyboardAngle = 0f;
            swipeAngle = 0f;
        }

        private Source ResolveSource()
        {
            if (GameSettings.SpoolControl == SpoolControl.Swipe) return Source.Swipe;
            if (SensorAvailable) return Source.Sensor;
            return Application.isEditor && !preferSwipeInEditor ? Source.Keyboard : Source.Swipe;
        }

        private void Update()
        {
            UpdateKeyboard();

            var sens = GameSettings.TiltSensitivity;
            var raw = ActiveSource switch
            {
<<<<<<< HEAD
                Source.Sensor => Mathf.DeltaAngle(neutral, ReadSensor()) * (invertSensor ? -1f : 1f),
                Source.Swipe => swipeAngle,
                _ => 0f
=======
                Source.Sensor => Mathf.DeltaAngle(neutral, ReadSensor()) * (invertSensor ? -1f : 1f) * sens,
                Source.Keyboard => keyboardAngle * sens,
                _ => swipeAngle * sens
>>>>>>> 6f127f04305f62db3939037254e7fbd311aad44d
            };

            var target = Mathf.Clamp(raw + keyboardAngle, -maxAngle, maxAngle);
            Angle = Mathf.Lerp(Angle, target, 1f - Mathf.Exp(-smoothing * Time.deltaTime));
        }

        private void UpdateKeyboard()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            var right = keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed ? 1f : 0f;
            var left = keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed ? 1f : 0f;
            keyboardAngle = Mathf.Clamp(keyboardAngle + (right - left) * keyboardSpeed * Time.deltaTime, -maxAngle, maxAngle);
            if (keyboard.spaceKey.wasPressedThisFrame) keyboardAngle = 0f;
        }

        private void OnPointerDown(Vector2 screen)
        {
            if (ActiveSource != Source.Swipe) return;
            dragging = true;
            lastX = screen.x;
        }

        private void OnPointerMoved(Vector2 screen)
        {
            if (!dragging) return;
            swipeAngle = Mathf.Clamp(swipeAngle + (screen.x - lastX) / Screen.width * swipeSensitivity, -maxAngle, maxAngle);
            lastX = screen.x;
        }

        private void OnPointerUp(Vector2 screen) => dragging = false;

        private static float ReadSensor()
        {
            var acceleration = Accelerometer.current.acceleration.ReadValue();
            return Mathf.Atan2(acceleration.x, -acceleration.y) * Mathf.Rad2Deg;
        }
    }
}
