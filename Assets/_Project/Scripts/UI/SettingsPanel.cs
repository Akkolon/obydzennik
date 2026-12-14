using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class SettingsPanel : MonoBehaviour
    {
        [Serializable]
        private sealed class LanguageButton
        {
            public Language language;
            public Button button;
            public Image background;
            public TMP_Text label;
        }

        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform panel;
        [SerializeField] private Button closeButton;

        [Header("Звук")]
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider voiceSlider;

        [Header("Язык")]
        [SerializeField] private List<LanguageButton> languages = new();

        [Header("Управление цевкой")]
        [SerializeField] private Slider tiltSensitivitySlider;
        [SerializeField] private Button tiltButton;
        [SerializeField] private Image tiltBackground;
        [SerializeField] private Button swipeButton;
        [SerializeField] private Image swipeBackground;
        [SerializeField] private GameObject noSensorNote;

        [Header("Прочее")]
        [SerializeField] private Toggle hapticsToggle;
        [SerializeField] private TMP_Text calibrationValue;
        [SerializeField] private Button calibrationMinus;
        [SerializeField] private Button calibrationPlus;
        [SerializeField, Min(1)] private int calibrationStep = 10;

        [Header("Цвета")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color selectedColor = new(0.72f, 0.13f, 0.11f);
        [SerializeField] private Color normalLabelColor = new(0.11f, 0.11f, 0.1f);
        [SerializeField] private Color selectedLabelColor = Color.white;

        public event Action Closed;

        public bool IsOpen => group != null && group.blocksRaycasts;

        private void Awake()
        {
            if (group != null) Panels.HideInstant(group);
            if (closeButton != null) closeButton.onClick.AddListener(Close);

            if (musicSlider != null)
            {
                musicSlider.onValueChanged.AddListener(value => AudioManager.SetVolume(AudioChannel.Music, value));
                AddReleaseSound(musicSlider);
            }
            if (sfxSlider != null)
            {
                sfxSlider.onValueChanged.AddListener(value => AudioManager.SetVolume(AudioChannel.Sfx, value));
                AddReleaseSound(sfxSlider);
            }
            if (voiceSlider != null)
            {
                voiceSlider.onValueChanged.AddListener(value =>
                {
                    AudioManager.SetVolume(AudioChannel.Voice, value);
                    Voice.Preview(Voice.MascotFrequency);
                });
                AddReleaseSound(voiceSlider);
            }

            if (tiltSensitivitySlider != null)
            {
                tiltSensitivitySlider.minValue = 0.5f;
                tiltSensitivitySlider.maxValue = 2f;
                tiltSensitivitySlider.onValueChanged.AddListener(value => GameSettings.TiltSensitivity = value);
                AddReleaseSound(tiltSensitivitySlider);
            }

            foreach (var entry in languages)
            {
                if (entry.button == null) continue;
                var language = entry.language;
                entry.button.onClick.AddListener(() =>
                {
                    Loc.SetLanguage(language);
                    AudioManager.PlaySfx(Sfx.Tap);
                    RefreshSelections();
                });
            }

            if (tiltButton != null) tiltButton.onClick.AddListener(() => SetControl(SpoolControl.Tilt));
            if (swipeButton != null) swipeButton.onClick.AddListener(() => SetControl(SpoolControl.Swipe));

            if (hapticsToggle != null)
            {
                hapticsToggle.onValueChanged.AddListener(value =>
                {
                    GameSettings.Haptics = value;
                    Juice.Vibrate();
                });
            }

            if (calibrationMinus != null) calibrationMinus.onClick.AddListener(() => ShiftCalibration(-calibrationStep));
            if (calibrationPlus != null) calibrationPlus.onClick.AddListener(() => ShiftCalibration(calibrationStep));
        }

        private void Update()
        {
            if (!IsOpen) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) Close();
        }

        public void Open()
        {
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(GameSettings.GetVolume(AudioChannel.Music));
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(GameSettings.GetVolume(AudioChannel.Sfx));
            if (voiceSlider != null) voiceSlider.SetValueWithoutNotify(GameSettings.GetVolume(AudioChannel.Voice));
            if (tiltSensitivitySlider != null) tiltSensitivitySlider.SetValueWithoutNotify(GameSettings.TiltSensitivity);
            if (hapticsToggle != null) hapticsToggle.SetIsOnWithoutNotify(GameSettings.Haptics);
            RefreshSelections();
            RefreshCalibration();
            Panels.Open(group, panel);
            AudioManager.PlaySfx(Sfx.PopupOpen);
        }

        public void Close()
        {
            if (!IsOpen) return;
            GameSettings.Save();
            Panels.Close(group);
            AudioManager.PlaySfx(Sfx.Tap);
            Closed?.Invoke();
        }

        private void SetControl(SpoolControl control)
        {
            GameSettings.SpoolControl = control;
            AudioManager.PlaySfx(Sfx.Tap);
            RefreshSelections();
        }

        private void ShiftCalibration(int milliseconds)
        {
            RhythmCalibration.OffsetMs += milliseconds;
            AudioManager.PlaySfx(Sfx.Tap);
            RefreshCalibration();
        }

        private void RefreshCalibration()
        {
            if (calibrationValue != null) calibrationValue.text = $"{RhythmCalibration.OffsetMs:+0;-0;0} ms";
        }

        private void RefreshSelections()
        {
            foreach (var entry in languages)
            {
                var active = entry.language == Loc.Current;
                if (entry.background != null) entry.background.color = active ? selectedColor : normalColor;
                if (entry.label != null) entry.label.color = active ? selectedLabelColor : normalLabelColor;
            }

            var sensor = TiltInput.SensorAvailable;
            var control = GameSettings.SpoolControl;
            var tiltActive = sensor && control == SpoolControl.Tilt;
            if (tiltButton != null) tiltButton.interactable = sensor;
            if (tiltBackground != null) tiltBackground.color = tiltActive ? selectedColor : normalColor;
            if (swipeBackground != null) swipeBackground.color = tiltActive ? normalColor : selectedColor;
            if (noSensorNote != null) noSensorNote.SetActive(!sensor);
        }

        private static void AddReleaseSound(Slider slider)
        {
            if (!slider.TryGetComponent<EventTrigger>(out var trigger)) trigger = slider.gameObject.AddComponent<EventTrigger>();
            var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            entry.callback.AddListener(_ => AudioManager.PlaySfx(Sfx.Tap));
            trigger.triggers.Add(entry);
        }
    }
}
