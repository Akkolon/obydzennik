using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class IntroStage : StageBase
    {
        public override bool RevealsTowelPiece => false;
        public override bool CountsTime => false;

        [SerializeField] private DialogueSystem dialogue;
        [SerializeField] private CanvasGroup slidesGroup;
        [SerializeField] private Image slideImage;
        [SerializeField] private Sprite[] openingSlides;
        [SerializeField, Min(0.2f)] private float slideDuration = 2f;
        [SerializeField, Min(0f)] private float fadeDuration = 0.4f;
        [SerializeField] private Button skipButton;
        [SerializeField] private RectTransform mascotFull;
        [SerializeField] private CanvasGroup mascotFullGroup;
        [SerializeField] private Vector2 mascotEnterOffset = new(500f, 0f);
        [SerializeField] private AudioClip music;

        private Vector2 mascotRest;
        private bool restCaptured;

        protected override void OnBegin()
        {
            if (!restCaptured)
            {
                mascotRest = mascotFull.anchoredPosition;
                restCaptured = true;
            }

            Context.Mascot.ShowChibi(false);
            slidesGroup.gameObject.SetActive(true);
            slidesGroup.alpha = 0f;
            mascotFullGroup.alpha = 0f;
            skipButton.gameObject.SetActive(true);
            skipButton.onClick.AddListener(Skip);
            AudioManager.PlayMusic(music);
            StartCoroutine(Run());
        }

        protected override void OnEnd()
        {
            StopAllCoroutines();
            skipButton.onClick.RemoveListener(Skip);
            skipButton.gameObject.SetActive(false);
            DOTween.Sequence()
                .SetLink(slidesGroup.gameObject)
                .Append(slidesGroup.DOFade(0f, fadeDuration))
                .Join(mascotFullGroup.DOFade(0f, fadeDuration))
                .OnComplete(() => slidesGroup.gameObject.SetActive(false));
            Context.Mascot.ShowChibi(true);
        }

        private IEnumerator Run()
        {
            var slides = new List<Sprite>(openingSlides);
            if (Level.villageGray != null) slides.Add(Level.villageGray);
            for (var i = 0; i < slides.Count; i++)
            {
                slideImage.sprite = slides[i];
                yield return slidesGroup.DOFade(1f, fadeDuration).SetLink(gameObject).WaitForCompletion();
                yield return new WaitForSeconds(slideDuration);
                if (i < slides.Count - 1) yield return slidesGroup.DOFade(0f, fadeDuration).SetLink(gameObject).WaitForCompletion();
            }

            if (slides.Count == 0) slidesGroup.alpha = 1f;

            AudioManager.PlaySfx(Sfx.MascotAppear);
            mascotFull.anchoredPosition = mascotRest + mascotEnterOffset;
            yield return DOTween.Sequence()
                .SetLink(gameObject)
                .Append(mascotFullGroup.DOFade(1f, 0.5f))
                .Join(mascotFull.DOAnchorPos(mascotRest, 0.5f).SetEase(Ease.OutCubic))
                .WaitForCompletion();

            var done = false;
            dialogue.Play(BuildLines(), () => done = true);
            yield return new WaitUntil(() => done);
            Complete(StageResult.Empty);
        }

        private List<DialogueLine> BuildLines()
        {
            var lines = new List<DialogueLine>();
            if (Level.intro != null) lines.AddRange(Level.intro.lines);
            var fact = Level.FactFor(Context.LevelIndex);
            if (!string.IsNullOrWhiteSpace(fact))
            {
                lines.Add(new DialogueLine { speaker = Speaker.Mascot, emotion = Emotion.Happy, key = fact });
            }

            return lines;
        }

        private void Skip()
        {
            StopAllCoroutines();
            dialogue.Skip();
            Complete(StageResult.Empty);
        }
    }
}
