using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Obydzennik
{
    public sealed class MascotHints : MonoBehaviour
    {
        [SerializeField] private CanvasGroup chibiGroup;
        [SerializeField] private RectTransform chibiRoot;
        [SerializeField] private CanvasGroup bubbleGroup;
        [SerializeField] private TMP_Text bubbleText;
        [SerializeField] private Transform pointer;
        [SerializeField, Min(0f)] private float slideDistance = 700f;
        [SerializeField, Min(0.05f)] private float slideDuration = 0.35f;
        [SerializeField, Min(0.5f)] private float defaultSayDuration = 2.5f;
        [SerializeField, Min(1f)] private float charactersPerSecond = 45f;
        [SerializeField, Min(0f)] private float voiceFrequency = Voice.MascotFrequency;
        [SerializeField, Min(1f)] private float idleHintDelay = 6f;
        [SerializeField, Min(1f)] private float pulseScale = 1.12f;

        private Coroutine sayRoutine;
        private Tween bubbleTween;
        private Tween pointerTween;
        private Tween pulseTween;
        private Tween chibiTween;
        private Transform pulseTarget;
        private Vector3 pulseBaseScale;
        private Func<Transform> idleTarget;
        private float lastActivity;
        private Vector2 shownPosition;
        private bool chibiShown;

        private Vector2 HiddenPosition => shownPosition + Vector2.down * slideDistance;

        private void Awake()
        {
            bubbleGroup.alpha = 0f;
            bubbleGroup.blocksRaycasts = false;
            shownPosition = chibiRoot.anchoredPosition;
            chibiRoot.anchoredPosition = HiddenPosition;
            chibiGroup.alpha = 0f;
            chibiGroup.blocksRaycasts = false;
            if (pointer != null) pointer.gameObject.SetActive(false);
        }

        private void OnEnable() => InputService.Instance.AnyFingerDown += OnAnyFinger;

        private void OnDisable()
        {
            if (InputService.HasInstance) InputService.Instance.AnyFingerDown -= OnAnyFinger;
        }

        private void Update()
        {
            if (idleTarget == null || Time.time - lastActivity < idleHintDelay) return;
            lastActivity = Time.time;
            var target = idleTarget();
            if (target != null) Pulse(target);
        }

        public void ShowChibi(bool show)
        {
            if (!show) HideBubble();
        }

        public void Say(string key, float duration = -1f) => SayText(Loc.Get(key), duration);

        public void SayText(string text, float duration = -1f)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            StopSaying();
            chibiRoot.DOComplete();
            var delay = chibiShown ? 0f : slideDuration;
            SlideChibi(true);
            chibiRoot.DOPunchScale(Vector3.one * 0.08f, 0.25f, 6, 0.5f).SetLink(gameObject);
            sayRoutine = StartCoroutine(SayRoutine(text, duration > 0f ? duration : defaultSayDuration, delay));
        }

        public void HideBubble()
        {
            StopSaying();
            bubbleGroup.alpha = 0f;
            SlideChibi(false);
        }

        public void PointAt(Vector3 world)
        {
            if (pointer == null) return;
            pointerTween.KillSafe();
            pointer.gameObject.SetActive(true);
            pointer.position = world;
            pointerTween = pointer.DOMove(world + new Vector3(0.25f, -0.25f, 0f), 0.45f)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine)
                .SetLink(pointer.gameObject);
        }

        public void PointSwipe(Vector3 from, Vector3 to)
        {
            if (pointer == null) return;
            pointerTween.KillSafe();
            pointer.gameObject.SetActive(true);
            pointer.position = from;
            pointerTween = DOTween.Sequence()
                .SetLink(pointer.gameObject)
                .Append(pointer.DOMove(to, 0.7f).SetEase(Ease.InOutQuad))
                .AppendInterval(0.3f)
                .AppendCallback(() => pointer.position = from)
                .AppendInterval(0.2f)
                .SetLoops(-1);
        }

        public void HidePointer()
        {
            pointerTween.KillSafe();
            if (pointer != null) pointer.gameObject.SetActive(false);
        }

        public void Pulse(Transform target)
        {
            StopPulse();
            pulseTarget = target;
            pulseBaseScale = target.localScale;
            pulseTween = target.DOScale(pulseBaseScale * pulseScale, 0.3f)
                .SetLoops(6, LoopType.Yoyo)
                .SetEase(Ease.InOutSine)
                .SetLink(target.gameObject)
                .OnKill(RestorePulse);
        }

        public void StopPulse()
        {
            pulseTween.KillSafe();
            RestorePulse();
        }

        public void WatchIdle(Func<Transform> target)
        {
            idleTarget = target;
            lastActivity = Time.time;
        }

        public void StopIdleWatch()
        {
            idleTarget = null;
            StopPulse();
        }

        private IEnumerator SayRoutine(string text, float hold, float delay)
        {
            bubbleText.text = string.Empty;
            yield return new WaitForSeconds(delay);
            bubbleTween = bubbleGroup.DOFade(1f, 0.2f).SetLink(gameObject);
            yield return Typewriter.Run(bubbleText, text, charactersPerSecond, voiceFrequency, null);
            yield return new WaitForSeconds(hold);
            bubbleTween = bubbleGroup.DOFade(0f, 0.25f).SetLink(gameObject);
            yield return bubbleTween.WaitForCompletion();
            SlideChibi(false);
            sayRoutine = null;
        }

        private void StopSaying()
        {
            if (sayRoutine != null) StopCoroutine(sayRoutine);
            sayRoutine = null;
            bubbleTween.KillSafe();
        }

        private void SlideChibi(bool visible)
        {
            chibiTween.KillSafe();
            chibiShown = visible;
            if (visible) chibiGroup.alpha = 1f;
            chibiTween = chibiRoot.DOAnchorPos(visible ? shownPosition : HiddenPosition, slideDuration)
                .SetEase(visible ? Ease.OutBack : Ease.InBack)
                .SetLink(gameObject);
            if (!visible) chibiTween.OnComplete(() => chibiGroup.alpha = 0f);
        }

        private void RestorePulse()
        {
            if (pulseTarget != null) pulseTarget.localScale = pulseBaseScale;
            pulseTarget = null;
        }

        private void OnAnyFinger(Vector2 screen) => lastActivity = Time.time;
    }
}
