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
        [SerializeField] private Image[] stars;
        [SerializeField] private Sprite starOn;
        [SerializeField] private Sprite starOff;
        [SerializeField] private TMP_Text praiseLabel;
        [SerializeField] private TMP_Text coinsLabel;
        [SerializeField] private Image villageImage;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private string[] praiseByStars =
        {
            "Обряд завершён. Деревня спасена!",
            "Добрая работа! Беда отступила.",
            "Выдатна! Ты настоящая мастерица!"
        };

        private void Awake()
        {
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
            nextButton.onClick.AddListener(OnNext);
            menuButton.onClick.AddListener(OnMenu);
        }

        public void Show(int starCount, int coins, bool hasNext, Sprite village)
        {
            nextButton.gameObject.SetActive(hasNext);
            if (villageImage != null)
            {
                villageImage.sprite = village;
                villageImage.enabled = village != null;
            }

            praiseLabel.text = praiseByStars[Mathf.Clamp(starCount - 1, 0, praiseByStars.Length - 1)];
            coinsLabel.text = "+0";
            foreach (var star in stars) star.sprite = starOff;

            group.blocksRaycasts = true;
            group.interactable = true;
            panel.localScale = Vector3.one * 0.8f;

            var sequence = DOTween.Sequence()
                .SetLink(gameObject)
                .Append(group.DOFade(1f, 0.3f))
                .Join(panel.DOScale(1f, 0.35f).SetEase(Ease.OutBack));

            for (var i = 0; i < stars.Length && i < starCount; i++)
            {
                var star = stars[i];
                sequence.AppendCallback(() =>
                {
                    star.sprite = starOn;
                    AudioManager.PlaySfx(Sfx.Star);
                });
                sequence.Append(star.rectTransform.DOPunchScale(Vector3.one * 0.4f, 0.3f, 6, 0.5f));
            }

            var shown = 0;
            sequence.AppendCallback(() => AudioManager.PlaySfx(Sfx.Coins));
            sequence.Append(DOTween.To(() => shown, v =>
            {
                shown = v;
                coinsLabel.text = $"+{v}";
            }, coins, 0.8f));
        }

        private static void OnNext()
        {
            if (GameManager.Instance != null) GameManager.Instance.StartNextLevel();
            else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private static void OnMenu()
        {
            if (GameManager.Instance != null) GameManager.Instance.OpenMenu();
            else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
