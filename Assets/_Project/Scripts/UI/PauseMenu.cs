using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private Button pauseButton;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform panel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mapButton;
        [SerializeField] private SettingsPanel settings;

        private bool allowed = true;

        public bool IsOpen => group.blocksRaycasts;

        public bool Allowed
        {
            get => allowed;
            set
            {
                allowed = value;
                if (pauseButton != null) pauseButton.gameObject.SetActive(value);
                if (!value && IsOpen) Resume();
            }
        }

        private void Awake()
        {
            Panels.HideInstant(group);
            pauseButton.onClick.AddListener(Open);
            resumeButton.onClick.AddListener(Resume);
            if (settingsButton != null) settingsButton.onClick.AddListener(() => settings.Open());
            if (restartButton != null) restartButton.onClick.AddListener(Restart);
            mapButton.onClick.AddListener(ToMap);
        }

        private void OnDestroy()
        {
            if (IsOpen) GamePause.Set(false);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame) return;
            if (settings != null && settings.IsOpen) return;
            if (IsOpen) Resume();
            else Open();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Open();
        }

        public void Open()
        {
            if (!allowed || IsOpen) return;
            GamePause.Set(true);
            Panels.Open(group, panel);
            AudioManager.PlaySfx(Sfx.PopupOpen);
        }

        public void Resume()
        {
            if (!IsOpen) return;
            if (settings != null && settings.IsOpen) settings.Close();
            Panels.Close(group);
            AudioManager.PlaySfx(Sfx.Tap);
            GamePause.Set(false);
        }

        private void Restart()
        {
            GamePause.Set(false);
            if (GameManager.Instance != null) GameManager.Instance.RestartLevel();
            else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void ToMap()
        {
            GamePause.Set(false);
            if (GameManager.Instance != null) GameManager.Instance.OpenMenu();
            else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
