using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class TowBundle : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;

        public bool IsGood { get; private set; }

        public void Setup(bool good, Sprite sprite)
        {
            IsGood = good;
            if (sprite != null) body.sprite = sprite;
        }

        public void SetOrder(int order) => body.sortingOrder = order;

        public Tween MoveTo(Vector3 position, float duration, float delay = 0f)
        {
            transform.DOKill();
            return transform.DOMove(position, duration).SetDelay(delay).SetEase(Ease.OutCubic).SetLink(gameObject);
        }

        public Tween FlyInto(Vector3 target, float duration)
        {
            transform.DOKill();
            body.sortingOrder += 100;
            return DOTween.Sequence()
                .SetLink(gameObject)
                .Append(transform.DOJump(target, 1.6f, 1, duration).SetEase(Ease.Linear))
                .Join(transform.DOScale(transform.localScale * 0.45f, duration).SetEase(Ease.InQuad))
                .Join(transform.DORotate(new Vector3(0f, 0f, Random.Range(-120f, 120f)), duration, RotateMode.FastBeyond360));
        }

        public Tween Reject(Vector3 towards, Vector3 home, float duration)
        {
            transform.DOKill();
            var halfway = Vector3.Lerp(home, towards, 0.35f);
            return DOTween.Sequence()
                .SetLink(gameObject)
                .Append(transform.DOMove(halfway, duration * 0.35f).SetEase(Ease.OutQuad))
                .Append(transform.DOMove(home, duration * 0.35f).SetEase(Ease.InQuad))
                .Append(transform.DOShakePosition(duration * 0.3f, new Vector3(0.15f, 0f, 0f), 20, 0f));
        }
    }
}
