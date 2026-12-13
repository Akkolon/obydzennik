using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class Knot : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private Sprite[] stages;
        [SerializeField] private ParticleSystem fibersPrefab;
        [SerializeField, Min(0.05f)] private float hitCooldown = 0.25f;

        private Tween pulse;
        private Vector3 baseScale;
        private int strength;
        private float nextHitTime;

        public bool IsUntied => strength <= 0;
        public bool CanBeHit => !IsUntied && Time.time >= nextHitTime;

        private void Awake() => baseScale = transform.localScale;

        public void Setup()
        {
            strength = Mathf.Max(1, stages?.Length ?? 1);
            nextHitTime = 0f;
            ApplySprite();
        }

        public void SetReady(bool ready)
        {
            pulse.KillSafe();
            if (IsUntied) return;
            body.color = ready ? Color.white : new Color(0.7f, 0.7f, 0.7f, 0.85f);
            transform.localScale = baseScale;
            if (!ready) return;
            pulse = transform.DOScale(baseScale * 1.12f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(gameObject);
        }

        public void Cooldown(float seconds) => nextHitTime = Time.time + seconds;

        public void CombOnce()
        {
            if (IsUntied) return;
            strength--;
            Cooldown(hitCooldown);
            AudioManager.PlaySfx(Sfx.KnotUntie);
            if (fibersPrefab != null)
            {
                var fibers = Instantiate(fibersPrefab, transform.position, Quaternion.identity);
                Destroy(fibers.gameObject, 2f);
            }

            if (IsUntied)
            {
                pulse.KillSafe();
                DOTween.Sequence()
                    .SetLink(gameObject)
                    .Append(transform.DOScale(0f, 0.2f).SetEase(Ease.InBack))
                    .Join(body.DOFade(0f, 0.2f))
                    .OnComplete(() => gameObject.SetActive(false));
                return;
            }

            ApplySprite();
            pulse.KillSafe();
            transform.localScale = baseScale;
            transform.DOComplete();
            transform.DOPunchScale(baseScale * 0.2f, 0.2f, 6, 0.5f).SetLink(gameObject);
        }

        private void ApplySprite()
        {
            if (stages == null || stages.Length == 0) return;
            body.sprite = stages[Mathf.Clamp(stages.Length - strength, 0, stages.Length - 1)];
        }
    }
}
