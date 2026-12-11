using UnityEngine;
using UnityEngine.InputSystem;

namespace Obydzennik
{
    public sealed class TiltInput : MonoBehaviour
    {
        public enum Source
        {
            Sensor,
            Keyboard,
            Finger
        }

        [SerializeField, Min(0.1f)] private float smoothing = 12f;
        [SerializeField, Min(1f)] private float maxAngle = 45f;
        [SerializeField] private bool invert;
        [SerializeField] private float keyboardSpeed = 60f;
        [SerializeField] private bool preferFingerInEditor;

        private float neutral;
        private float keyboardAngle;
        private float fingerAngle;
        private bool fingerDown;

        public float Angle { get; private set; }
        public Source ActiveSource { get; private set; }

        private void OnEnable()
        {
            var accelerometer = Accelerometer.current;
            if (accelerometer != null)
            {
                InputSystem.EnableDevice(accelerometer);
                ActiveSource = Source.Sensor;
            }
            else
            {
                ActiveSource = Application.isEditor && !preferFingerInEditor ? Source.Keyboard : Source.Finger;
            }

            var input = InputService.Instance;
            input.PointerDown += OnPointer;
            input.PointerMoved += OnPointer;
            input.PointerUp += OnPointerUp;
            Calibrate();
        }

        private void OnDisable()
        {
            if (ActiveSource == Source.Sensor && Accelerometer.current != null) InputSystem.DisableDevice(Accelerometer.current);
            if (!InputService.HasInstance) return;
            var input = InputService.Instance;
            input.PointerDown -= OnPointer;
            input.PointerMoved -= OnPointer;
            input.PointerUp -= OnPointerUp;
        }

        public void Calibrate()
        {
            neutral = ActiveSource == Source.Sensor ? ReadSensor() : 0f;
            keyboardAngle = 0f;
            fingerAngle = 0f;
            Angle = 0f;
        }

        private void Update()
        {
            if (ActiveSource == Source.Keyboard) UpdateKeyboard();
            if (!fingerDown) fingerAngle = Mathf.MoveTowards(fingerAngle, 0f, maxAngle * 2f * Time.deltaTime);

            var raw = ActiveSource switch
            {
                Source.Sensor => Mathf.DeltaAngle(neutral, ReadSensor()),
                Source.Keyboard => keyboardAngle,
                _ => fingerAngle
            };

            if (invert) raw = -raw;
            var target = Mathf.Clamp(raw, -maxAngle, maxAngle);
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

        private void OnPointer(Vector2 screen)
        {
            if (ActiveSource != Source.Finger) return;
            fingerDown = true;
            fingerAngle = (screen.x / Screen.width - 0.5f) * 2f * maxAngle;
        }

        private void OnPointerUp(Vector2 screen) => fingerDown = false;

        private static float ReadSensor()
        {
            var acceleration = Accelerometer.current.acceleration.ReadValue();
            return Mathf.Atan2(acceleration.x, -acceleration.y) * Mathf.Rad2Deg;
        }
    }
}
