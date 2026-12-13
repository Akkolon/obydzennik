using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class SpinningStage : StageBase
    {
        public override ScoreCategory Category => ScoreCategory.Rhythm;

        [SerializeField] private RhythmEngine engine;
        [SerializeField] private RhythmNoteView notePrefab;
        [SerializeField] private Sprite[] noteSprites;
        [SerializeField] private Transform noteSpawn;
        [SerializeField] private Transform hitPoint;
        [SerializeField] private SpriteRenderer thread;
        [SerializeField] private Transform spindle;
        [SerializeField] private JudgementPopup popup;
        [SerializeField, Min(0.1f)] private float startLength = 1f;
        [SerializeField, Min(0.5f)] private float maxLength = 7f;
        [SerializeField] private float perfectStep = 0.25f;
        [SerializeField] private float goodStep = 0.15f;
        [SerializeField] private float missStep = 0.3f;
        [SerializeField] private float emptyTapStep = 0.1f;
        [SerializeField] private string hintKey = "spinning.hint";

        private readonly Dictionary<RhythmNote, RhythmNoteView> views = new();
        private float length;
        private float shownLength;
        private int noteSpriteIndex;
        private Tween lengthTween;

        protected override void OnBegin()
        {
            if (Level.spinningBeatMap == null)
            {
                Debug.LogWarning("SpinningStage: в LevelData не задан spinningBeatMap.");
                Complete(StageResult.Empty);
                return;
            }

            thread.drawMode = SpriteDrawMode.Simple;
            length = startLength;
            SetThreadLength(length);
            engine.NoteSpawned += OnSpawned;
            engine.NoteJudged += OnJudged;
            engine.EmptyTap += OnEmptyTap;
            engine.Finished += OnFinished;
            AudioManager.StopMusic(0.3f);
            Context.Mascot.Say(hintKey);
            engine.Play(Level.spinningBeatMap, Context.Tuning.RhythmRate);
        }

        protected override void OnEnd()
        {
            StopAllCoroutines();
            engine.NoteSpawned -= OnSpawned;
            engine.NoteJudged -= OnJudged;
            engine.EmptyTap -= OnEmptyTap;
            engine.Finished -= OnFinished;
            engine.Stop();
            foreach (var view in views.Values)
            {
                if (view != null) Destroy(view.gameObject);
            }

            views.Clear();
            popup.Hide();
        }

        private void Update()
        {
            if (spindle != null) spindle.position = thread.transform.TransformPoint(new Vector3(0f, thread.sprite.bounds.min.y, 0f));
            if (!engine.IsPlaying) return;
            foreach (var pair in views)
            {
                var progress = 1f - (float)(engine.TimeUntil(pair.Key) / engine.ApproachTime);
                pair.Value.transform.position = Vector3.LerpUnclamped(noteSpawn.position, hitPoint.position, progress);
            }
        }

        private void OnSpawned(RhythmNote note)
        {
            var view = Instantiate(notePrefab, noteSpawn.position, Quaternion.identity, transform);
            views[note] = view;
            if (noteSprites is not { Length: > 0 }) return;
            noteSpriteIndex = (noteSpriteIndex + Random.Range(1, noteSprites.Length)) % noteSprites.Length;
            view.SetSprite(noteSprites[noteSpriteIndex]);
        }

        private void OnJudged(RhythmNote note, Judgement judgement, double offset)
        {
            if (views.Remove(note, out var view))
            {
                if (judgement == Judgement.Miss) view.Fade();
                else view.Pop();
            }

            popup.Show(judgement);
            if (judgement == Judgement.Miss)
            {
                RegisterMiss();
                Jerk(missStep);
                return;
            }

            RegisterHit();
            ChangeLength(judgement == Judgement.Perfect ? perfectStep : goodStep);
            if (spindle != null)
            {
                spindle.DOComplete();
                spindle.DOPunchScale(new Vector3(0.25f, 0f, 0f), 0.2f, 8, 0.5f).SetLink(spindle.gameObject);
            }

            AudioManager.PlaySfx(Sfx.RhythmHit);
        }

        private void OnEmptyTap()
        {
            RegisterMiss();
            Jerk(emptyTapStep);
        }

        private void Jerk(float step)
        {
            ChangeLength(-step);
            thread.transform.DOComplete();
            thread.transform.DOPunchPosition(Vector3.up * 0.3f, 0.25f, 8, 0.5f).SetLink(thread.gameObject);
            AudioManager.PlaySfx(Sfx.RhythmMiss);
            Juice.Vibrate();
        }

        private void ChangeLength(float delta)
        {
            length = Mathf.Clamp(length + delta, startLength * 0.5f, maxLength);
            lengthTween.KillSafe();
            lengthTween = DOTween.To(() => shownLength, SetThreadLength, length, 0.15f).SetLink(gameObject);
        }

        private void SetThreadLength(float value)
        {
            shownLength = value;
            var scale = thread.transform.localScale;
            scale.y = value / thread.sprite.bounds.size.y;
            thread.transform.localScale = scale;
        }

        private void OnFinished() => StartCoroutine(Finish());

        private IEnumerator Finish()
        {
            AudioManager.PlaySfx(Sfx.StageComplete);
            yield return new WaitForSeconds(0.6f);
            Complete();
        }
    }
}
