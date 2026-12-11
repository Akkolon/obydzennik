using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class BeatPulse : MonoBehaviour
    {
        [SerializeField] private RhythmEngine engine;
        [SerializeField] private Transform target;
        [SerializeField] private SpriteRenderer flash;
        [SerializeField, Min(0f)] private float beatPunch = 0.12f;
        [SerializeField, Min(0f)] private float barPunch = 0.25f;
        [SerializeField, Range(0f, 1f)] private float flashAlpha = 0.6f;
        [SerializeField, Min(0.05f)] private float duration = 0.18f;

        private Vector3 baseScale;
        private Tween scaleTween;
        private Tween flashTween;

        private void Awake()
        {
            if (target == null) target = transform;
            baseScale = target.localScale;
            SetFlash(0f);
        }

        private void OnEnable()
        {
            if (engine != null) engine.Beat += OnBeat;
        }

        private void OnDisable()
        {
            if (engine != null) engine.Beat -= OnBeat;
            scaleTween.KillSafe();
            flashTween.KillSafe();
            target.localScale = baseScale;
            SetFlash(0f);
        }

        private void OnBeat(int beat, bool barStart)
        {
            scaleTween.KillSafe();
            target.localScale = baseScale;
            scaleTween = target.DOPunchScale(baseScale * (barStart ? barPunch : beatPunch), duration, 4, 0.5f).SetLink(gameObject);
            if (flash == null) return;
            flashTween.KillSafe();
            SetFlash(barStart ? flashAlpha : flashAlpha * 0.5f);
            flashTween = flash.DOFade(0f, duration).SetLink(gameObject);
        }

        private void SetFlash(float alpha)
        {
            if (flash == null) return;
            var color = flash.color;
            color.a = alpha;
            flash.color = color;
        }
    }
}
