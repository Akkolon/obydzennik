using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class LevelStartPopup : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform panel;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text disasterLabel;
        [SerializeField] private Image disasterIcon;
        [SerializeField] private Button playButton;
        [SerializeField] private Button closeButton;

        private int levelIndex;

        public bool IsOpen => group.blocksRaycasts;

        private void Awake()
        {
            SetVisible(false);
            group.alpha = 0f;
            playButton.onClick.AddListener(Play);
            closeButton.onClick.AddListener(Hide);
        }

        public void Show(int index, LevelData data)
        {
            levelIndex = index;
            titleLabel.text = data != null ? data.title : $"Уровень {index + 1}";
            disasterLabel.text = data != null ? $"Беда: {DisasterNames.Get(data.disaster)}" : string.Empty;
            if (disasterIcon != null)
            {
                disasterIcon.sprite = data != null ? data.disasterIcon : null;
                disasterIcon.enabled = disasterIcon.sprite != null;
            }

            SetVisible(true);
            AudioManager.PlaySfx(Sfx.PopupOpen);
            panel.localScale = Vector3.one * 0.8f;
            group.DOKill();
            group.DOFade(1f, 0.2f).SetLink(gameObject);
            panel.DOScale(1f, 0.25f).SetEase(Ease.OutBack).SetLink(gameObject);
        }

        public void Hide()
        {
            SetVisible(false);
            group.DOKill();
            group.DOFade(0f, 0.15f).SetLink(gameObject);
        }

        private void Play()
        {
            AudioManager.PlaySfx(Sfx.Tap);
            if (GameManager.Instance != null) GameManager.Instance.StartLevel(levelIndex);
            else Debug.LogWarning("LevelStartPopup: нет GameManager — запусти игру со сцены Boot.");
        }

        private void SetVisible(bool visible)
        {
            group.blocksRaycasts = visible;
            group.interactable = visible;
        }
    }
}
