using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class WeavingStage : StageBase
    {
        public override ScoreCategory Category => ScoreCategory.Rhythm;

        [SerializeField] private RhythmEngine engine;
        [SerializeField] private Transform shuttle;
        [SerializeField] private SpriteRenderer shuttleThread;
        [SerializeField] private Sprite redThreadSprite;
        [SerializeField] private Sprite whiteThreadSprite;
        [SerializeField] private Transform leftEdge;
        [SerializeField] private Transform rightEdge;
        [SerializeField] private Transform clothRoot;
        [SerializeField] private SpriteRenderer rowPrefab;
        [SerializeField] private Sprite redRowSprite;
        [SerializeField] private Sprite whiteRowSprite;
        [SerializeField, Min(0.01f)] private float rowHeight = 0.14f;
        [SerializeField] private Transform beater;
        [SerializeField] private Transform targetRing;
        [SerializeField] private Transform approachRing;
        [SerializeField, Min(1f)] private float ringStartScale = 2.5f;
        [SerializeField] private JudgementPopup popup;
        [SerializeField, Min(0.05f)] private float throwDuration = 0.22f;
        [SerializeField] private Transform rollTarget;
        [SerializeField] private string hintKey = "weaving.hint";

        private readonly List<Color> rows = new();
        private readonly List<SpriteRenderer> rowViews = new();
        private readonly List<RhythmNote> active = new();
        private Vector3 clothStart;
        private Vector3 clothScale;
        private bool startCaptured;
        private bool atLeft;
        private bool finishing;
        private int patternIndex;
        private Tween shuttleTween;

        protected override void OnBegin()
        {
            if (!startCaptured)
            {
                clothStart = clothRoot.localPosition;
                clothScale = clothRoot.localScale;
                startCaptured = true;
            }

            if (Level.weavingBeatMap == null)
            {
                Debug.LogWarning("WeavingStage: в LevelData не задан weavingBeatMap.");
                Complete(StageResult.Empty);
                return;
            }

            foreach (var view in rowViews)
            {
                if (view != null) Destroy(view.gameObject);
            }

            rowViews.Clear();
            rows.Clear();
            active.Clear();
            patternIndex = 0;
            atLeft = true;
            finishing = false;
            clothRoot.localPosition = clothStart;
            clothRoot.localScale = clothScale;
            shuttle.position = leftEdge.position;
            ShowThread(CurrentColor());
            HideRings();

            engine.NoteSpawned += OnSpawned;
            engine.NoteJudged += OnJudged;
            engine.Finished += OnFinished;
            AudioManager.StopMusic(0.3f);
            Context.Mascot.Say(hintKey);
            engine.Play(Level.weavingBeatMap, Context.Tuning.RhythmRate);
        }

        protected override void OnEnd()
        {
            StopAllCoroutines();
            Unsubscribe();
            engine.Stop();
            popup.Hide();
            HideRings();
            Context.WovenRows = rows.ToArray();
        }

        private void Update()
        {
            if (!engine.IsPlaying || active.Count == 0)
            {
                approachRing.gameObject.SetActive(false);
                return;
            }

            var progress = Mathf.Max(0f, 1f - (float)(engine.TimeUntil(active[0]) / engine.ApproachTime));
            targetRing.gameObject.SetActive(true);
            approachRing.gameObject.SetActive(true);
            approachRing.position = targetRing.position;
            approachRing.localScale = targetRing.localScale * Mathf.LerpUnclamped(ringStartScale, 1f, progress);
        }

        private void OnSpawned(RhythmNote note) => active.Add(note);

        private void OnJudged(RhythmNote note, Judgement judgement, double offset)
        {
            active.Remove(note);
            if (finishing) return;
            popup.Show(judgement);
            if (judgement == Judgement.Miss)
            {
                RegisterMiss();
                FailThrow();
                return;
            }

            RegisterHit();
            Throw();
            AddRow();
        }

        private void Throw()
        {
            shuttleTween.KillSafe(true);
            var target = atLeft ? rightEdge.position : leftEdge.position;
            atLeft = !atLeft;
            AudioManager.PlaySfx(Sfx.Shuttle);
            shuttleTween = DOTween.Sequence()
                .SetLink(gameObject)
                .Append(shuttle.DOMove(target, throwDuration).SetEase(Ease.OutQuad))
                .AppendCallback(Beat);
        }

        private void FailThrow()
        {
            shuttleTween.KillSafe(true);
            var home = atLeft ? leftEdge.position : rightEdge.position;
            var middle = Vector3.Lerp(leftEdge.position, rightEdge.position, 0.5f);
            AudioManager.PlaySfx(Sfx.RhythmMiss);
            Juice.Vibrate();
            shuttleTween = DOTween.Sequence()
                .SetLink(gameObject)
                .Append(shuttle.DOMove(middle, throwDuration * 0.8f).SetEase(Ease.OutQuad))
                .Append(shuttle.DOMove(home, throwDuration * 0.5f).SetEase(Ease.InQuad));
        }

        private void Beat()
        {
            if (beater != null)
            {
                beater.DOComplete();
                beater.DOPunchPosition(Vector3.down * 0.15f, 0.15f, 6, 0.5f).SetLink(beater.gameObject);
            }

            AudioManager.PlaySfx(Sfx.Beater);
        }

        private void AddRow()
        {
            var color = CurrentColor();
            rows.Add(color);
            var row = Instantiate(rowPrefab, clothRoot);
            row.drawMode = SpriteDrawMode.Simple;
            row.sprite = IsRed(color) ? redRowSprite : whiteRowSprite;
            row.color = Color.white;
            row.transform.localPosition = new Vector3(0f, (rows.Count - 1) * rowHeight, 0f);
            var scale = rowPrefab.transform.localScale;
            row.transform.localScale = new Vector3(0f, scale.y, scale.z);
            row.transform.DOScaleX(scale.x, throwDuration).SetLink(row.gameObject);
            rowViews.Add(row);
            clothRoot.DOLocalMoveY(clothStart.y - rows.Count * rowHeight, 0.15f).SetLink(gameObject);

            patternIndex++;
            var nextColor = CurrentColor();
            if (nextColor != color)
            {
                ShowThread(nextColor);
                shuttleThread.transform.DOComplete();
                shuttleThread.transform.DOPunchScale(Vector3.one * 0.3f, 0.25f, 6, 0.5f).SetLink(shuttleThread.gameObject);
            }

            if (rows.Count >= Level.rowsToWeave) StartCoroutine(Finish());
        }

        private void ShowThread(Color color)
        {
            shuttleThread.sprite = IsRed(color) ? redThreadSprite : whiteThreadSprite;
            shuttleThread.color = Color.white;
        }

        private static bool IsRed(Color color) => color.r - color.g > 0.3f;

        private Color CurrentColor() =>
            Level.stripePattern is { Length: > 0 } pattern ? pattern[patternIndex % pattern.Length] : Color.white;

        private void OnFinished() => StartCoroutine(Finish());

        private IEnumerator Finish()
        {
            if (finishing) yield break;
            finishing = true;
            Unsubscribe();
            engine.Stop();
            HideRings();
            Context.WovenRows = rows.ToArray();
            AudioManager.PlaySfx(Sfx.StageComplete);
            yield return new WaitForSeconds(0.4f);
            var sequence = DOTween.Sequence()
                .SetLink(gameObject)
                .Append(clothRoot.DOScaleY(clothScale.y * 0.15f, 0.5f).SetEase(Ease.InCubic));
            if (rollTarget != null) sequence.Join(clothRoot.DOMove(rollTarget.position, 0.5f));
            yield return sequence.WaitForCompletion();
            Complete();
        }

        private void HideRings()
        {
            targetRing.gameObject.SetActive(false);
            approachRing.gameObject.SetActive(false);
        }

        private void Unsubscribe()
        {
            engine.NoteSpawned -= OnSpawned;
            engine.NoteJudged -= OnJudged;
            engine.Finished -= OnFinished;
        }
    }
}
