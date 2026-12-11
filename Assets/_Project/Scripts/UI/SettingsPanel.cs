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

        public bool IsOpen => group.blocksRaycasts;

        private void Awake()
        {
            Panels.HideInstant(group);
            closeButton.onClick.AddListener(Close);

            musicSlider.onValueChanged.AddListener(value => AudioManager.SetVolume(AudioChannel.Music, value));
            sfxSlider.onValueChanged.AddListener(value => AudioManager.SetVolume(AudioChannel.Sfx, value));
            voiceSlider.onValueChanged.AddListener(value =>
            {
                AudioManager.SetVolume(AudioChannel.Voice, value);
                Voice.Preview(Voice.MascotFrequency);
            });
            AddReleaseSound(sfxSlider);

            foreach (var entry in languages)
            {
                var language = entry.language;
                entry.button.onClick.AddListener(() =>
                {
                    Loc.SetLanguage(language);
                    AudioManager.PlaySfx(Sfx.Tap);
                    RefreshSelections();
                });
            }

            tiltButton.onClick.AddListener(() => SetControl(SpoolControl.Tilt));
            swipeButton.onClick.AddListener(() => SetControl(SpoolControl.Swipe));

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
            musicSlider.SetValueWithoutNotify(GameSettings.GetVolume(AudioChannel.Music));
            sfxSlider.SetValueWithoutNotify(GameSettings.GetVolume(AudioChannel.Sfx));
            voiceSlider.SetValueWithoutNotify(GameSettings.GetVolume(AudioChannel.Voice));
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
            tiltButton.interactable = sensor;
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
