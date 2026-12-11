using DG.Tweening;
using UnityEngine;
    1
namespace Obydzennik
{
    public sealed class Basket : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private Transform mouth;
        [SerializeField] private float dropHeight = 12f;
        [SerializeField, Range(0f, 1f)] private float startAlpha = 0.4f;
        [SerializeField] private float dropDuration = 0.5f;
        [SerializeField] private float fadeInDuration = 0.3f;

        private Vector3 restPosition;
        private Vector3 restScale;
        private bool initialized;
        private Tween bounce;

        public Vector3 MouthPosition => mouth != null ? mouth.position : transform.position;

        private void Awake() => Initialize();

        private void Initialize()
        {
            if (initialized) return;
            initialized = true;
            restPosition = transform.position;
            restScale = transform.localScale;
            gameObject.SetActive(false);
        }

        public void ShowInstant()
        {
            Initialize();
            gameObject.SetActive(true);
            transform.position = restPosition;
            transform.localScale = restScale;
            SetAlpha(1f);
        }

        public Tween Drop(float delay)
        {
            Initialize();
            gameObject.SetActive(true);
            transform.DOKill();
            transform.position = restPosition + Vector3.up * dropHeight;
            transform.localScale = restScale;
            SetAlpha(startAlpha);
            return DOTween.Sequence()
                .SetLink(gameObject)
                .AppendInterval(delay)
                .Append(transform.DOMove(restPosition, dropDuration).SetEase(Ease.InQuad))
                .AppendCallback(() =>
                {
                    AudioManager.PlaySfx(Sfx.BasketLand);
                    Juice.Shake(0.12f, 0.18f);
                })
                .Append(body.DOFade(1f, fadeInDuration))
                .Join(transform.DOPunchScale(new Vector3(0.12f, -0.18f, 0f), 0.3f, 6, 0.5f));
        }

        public void Bounce()
        {
            bounce.KillSafe(true);
            transform.localScale = restScale;
            bounce = transform.DOPunchScale(Vector3.one * 0.1f, 0.25f, 6, 0.6f).SetLink(gameObject);
        }

        public Tween MoveToFront(Vector3 position, float scaleMultiplier, float duration)
        {
            bounce.KillSafe(true);
            return DOTween.Sequence()
                .SetLink(gameObject)
                .Append(transform.DOMove(position, duration).SetEase(Ease.InOutCubic))
                .Join(transform.DOScale(restScale * scaleMultiplier, duration).SetEase(Ease.InOutCubic));
        }

        public Tween Dissolve(Vector3 offset, float scaleMultiplier, float duration)
        {
            bounce.KillSafe(true);
            return DOTween.Sequence()
                .SetLink(gameObject)
                .Append(transform.DOMove(transform.position + offset, duration).SetEase(Ease.InOutSine))
                .Join(transform.DOScale(transform.localScale * scaleMultiplier, duration))
                .Join(body.DOFade(0f, duration))
                .OnComplete(() => gameObject.SetActive(false));
        }

        private void SetAlpha(float alpha)
        {
            var color = body.color;
            color.a = alpha;
            body.color = color;
        }
    }
}
