using System;
using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class StillFinale : FinaleSequence
    {
        private const int BackdropOrder = 100;
        private const int HerdOrder = 110;

        [SerializeField] private SpriteRenderer backdrop;
        [SerializeField] private SpriteRenderer herd;
        [SerializeField] private Transform moveStart;
        [SerializeField] private Transform moveEnd;
        [SerializeField, Min(0.1f)] private float startScale = 0.6f;
        [SerializeField, Min(0.1f)] private float endScale = 0.8f;
        [SerializeField, Min(0.1f)] private float moveDuration = 5f;
        [SerializeField, Min(0f)] private float bobHeight = 0.06f;
        [SerializeField, Min(0.1f)] private float bobPeriod = 0.6f;
        [SerializeField, Min(0.1f)] private float fadeDuration = 0.8f;
        [SerializeField, Min(0f)] private float endHold = 0.8f;
        [SerializeField] private string startSfx = Sfx.Moo;

        public override void Play(StageContext context, Action onDone)
        {
            if (backdrop == null || herd == null || moveStart == null || moveEnd == null)
            {
                Debug.LogError("StillFinale: заполни Backdrop, Herd, Move Start и Move End.", this);
                onDone?.Invoke();
                return;
            }

            Show(backdrop, BackdropOrder);
            Show(herd, HerdOrder);
            Cover(context.Camera);
            Place(0f);

            herd.DOFade(1f, fadeDuration).From(0f).SetLink(herd.gameObject);
            AudioManager.PlaySfx(startSfx);

            DOTween.Sequence()
                .SetLink(gameObject)
                .Append(DOVirtual.Float(0f, 1f, moveDuration, Place).SetEase(Ease.Linear))
                .AppendInterval(endHold)
                .OnComplete(() => onDone?.Invoke());
        }

        private static void Show(SpriteRenderer target, int order)
        {
            target.gameObject.SetActive(true);
            target.enabled = true;
            target.sortingLayerID = 0;
            target.sortingOrder = order;
            target.color = Color.white;
        }

        private void Cover(Camera view)
        {
            var height = view.orthographicSize * 2f;
            var width = height * view.aspect;
            var size = backdrop.sprite.bounds.size;
            var scale = Mathf.Max(width / size.x, height / size.y);
            var center = view.transform.position;
            backdrop.transform.position = new Vector3(center.x, center.y, 0f);
            backdrop.transform.localScale = new Vector3(scale, scale, 1f);
        }

        private void Place(float progress)
        {
            var bob = Mathf.Abs(Mathf.Sin(progress * moveDuration / bobPeriod * Mathf.PI)) * bobHeight;
            var position = Vector3.Lerp(moveStart.position, moveEnd.position, progress) + Vector3.up * bob;
            position.z = 0f;
            var scale = Mathf.Lerp(startScale, endScale, progress);
            herd.transform.position = position;
            herd.transform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
