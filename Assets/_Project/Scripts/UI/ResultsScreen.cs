using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class ResultsScreen : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform panel;
        [SerializeField] private LocalizedText phraseLabel;
        [SerializeField] private RectTransform[] tiles;
        [SerializeField] private TMP_Text towValue;
        [SerializeField] private TMP_Text rhythmValue;
        [SerializeField] private TMP_Text timeValue;
        [SerializeField] private RectTransform yarnBadge;
        [SerializeField] private TMP_Text yarnLabel;
        [SerializeField] private GameObject giftRow;
        [SerializeField] private LocalizedText giftLabel;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button retryButton;
        [SerializeField, Range(0f, 1f)] private float greatThreshold = 0.9f;
        [SerializeField, Range(0f, 1f)] private float goodThreshold = 0.7f;
        [SerializeField] private float mascotVoiceFrequency = Voice.MascotFrequency;

        private void Awake()
        {
            Panels.HideInstant(group);
            continueButton.onClick.AddListener(OnContinue);
            if (retryButton != null) retryButton.onClick.AddListener(OnRetry);
        }

        public void Show(LevelResult result, RewardBreakdown reward)
        {
            var average = result.Average;
            phraseLabel.SetKey(average >= greatThreshold ? "results.phrase.great" : average >= goodThreshold ? "results.phrase.good" : "results.phrase.ok");
            towValue.text = LevelResult.FormatPercent(result.TowAccuracy);
            rhythmValue.text = LevelResult.FormatPercent(result.RhythmAccuracy);
            timeValue.text = LevelResult.FormatTime(result.Seconds);
            yarnLabel.text = "+0";
            if (giftRow != null) giftRow.SetActive(false);
            foreach (var tile in tiles) tile.localScale = Vector3.zero;
            yarnBadge.localScale = Vector3.zero;

            var sequence = Panels.Open(group, panel, 0.35f).SetUpdate(false);
            sequence.AppendCallback(SpeakPhrase);
            foreach (var tile in tiles)
            {
                sequence.AppendCallback(() => AudioManager.PlaySfx(Sfx.PopupOpen));
                sequence.Append(tile.DOScale(1f, 0.25f).SetEase(Ease.OutBack));
            }

            sequence.Append(yarnBadge.DOScale(1f, 0.25f).SetEase(Ease.OutBack));
            if (reward.Earned > 0)
            {
                var shown = 0;
                sequence.AppendCallback(() => AudioManager.PlaySfx(Sfx.Coins));
                sequence.Append(DOTween.To(() => shown, value =>
                {
                    shown = value;
                    yarnLabel.text = $"+{value}";
                }, reward.Earned, 0.8f));
            }

            if (reward.Gift <= 0 || giftRow == null) return;
            sequence.AppendInterval(0.2f);
            sequence.AppendCallback(() =>
            {
                giftRow.SetActive(true);
                giftLabel.SetKey("results.gift", reward.Gift);
                giftRow.transform.localScale = Vector3.zero;
                giftRow.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetLink(giftRow);
                AudioManager.PlaySfx(Sfx.Purchase);
            });
        }

        private void SpeakPhrase()
        {
            var label = phraseLabel.Label;
            StartCoroutine(Typewriter.Run(label, label.text, 40f, mascotVoiceFrequency, null));
        }

        private static void OnContinue()
        {
            AudioManager.PlaySfx(Sfx.Tap);
            if (GameManager.Instance != null) GameManager.Instance.OpenMenu();
            else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private static void OnRetry()
        {
            AudioManager.PlaySfx(Sfx.Tap);
            if (GameManager.Instance != null) GameManager.Instance.RestartLevel();
            else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
