using System;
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
        [SerializeField, Min(0.5f)] private float defaultSayDuration = 2.5f;
        [SerializeField, Min(1f)] private float idleHintDelay = 6f;
        [SerializeField, Min(1f)] private float pulseScale = 1.12f;

        private Tween bubbleTween;
        private Tween pointerTween;
        private Tween pulseTween;
        private Tween chibiTween;
        private Transform pulseTarget;
        private Vector3 pulseBaseScale;
        private Func<Transform> idleTarget;
        private float lastActivity;

        private void Awake()
        {
            bubbleGroup.alpha = 0f;
            bubbleGroup.blocksRaycasts = false;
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
            chibiTween.KillSafe();
            chibiTween = chibiGroup.DOFade(show ? 1f : 0f, 0.3f).SetLink(gameObject);
            if (!show) bubbleGroup.alpha = 0f;
        }

        public void Say(string text, float duration = -1f)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            bubbleTween.KillSafe();
            bubbleText.text = text;
            chibiRoot.DOComplete();
            chibiRoot.DOPunchScale(Vector3.one * 0.08f, 0.25f, 6, 0.5f).SetLink(gameObject);
            bubbleTween = DOTween.Sequence()
                .SetLink(gameObject)
                .Append(bubbleGroup.DOFade(1f, 0.2f))
                .AppendInterval(duration > 0f ? duration : defaultSayDuration)
                .Append(bubbleGroup.DOFade(0f, 0.25f));
        }

        public void HideBubble()
        {
            bubbleTween.KillSafe();
            bubbleGroup.alpha = 0f;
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

        private void RestorePulse()
        {
            if (pulseTarget != null) pulseTarget.localScale = pulseBaseScale;
            pulseTarget = null;
        }

        private void OnAnyFinger(Vector2 screen) => lastActivity = Time.time;
    }
}
