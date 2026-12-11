using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class Clutter : MonoBehaviour
    {
        [SerializeField] private ParticleSystem dustPrefab;
        [SerializeField, Min(0.05f)] private float removeDuration = 0.25f;

        public bool IsRemoved { get; private set; }

        public void Remove()
        {
            if (IsRemoved) return;
            IsRemoved = true;
            GetComponent<Collider2D>().enabled = false;
            AudioManager.PlaySfx(Sfx.Poof);
            if (dustPrefab != null)
            {
                var dust = Instantiate(dustPrefab, transform.position, Quaternion.identity);
                Destroy(dust.gameObject, 2f);
            }

            var sequence = DOTween.Sequence().SetLink(gameObject);
            sequence.Append(transform.DOScale(0f, removeDuration).SetEase(Ease.InBack));
            var body = GetComponentInChildren<SpriteRenderer>();
            if (body != null) sequence.Join(body.DOFade(0f, removeDuration));
            sequence.OnComplete(() => gameObject.SetActive(false));
        }
    }
}
