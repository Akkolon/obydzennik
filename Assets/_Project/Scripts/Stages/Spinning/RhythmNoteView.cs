using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class RhythmNoteView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private Color missColor = new(0.6f, 0.2f, 0.2f);

        public void SetSprite(Sprite sprite) => body.sprite = sprite;

        public void Pop()
        {
            transform.DOScale(transform.localScale * 1.6f, 0.15f).SetLink(gameObject);
            body.DOFade(0f, 0.15f).SetLink(gameObject);
            Destroy(gameObject, 0.2f);
        }

        public void Fade()
        {
            body.color = missColor;
            body.DOFade(0f, 0.25f).SetLink(gameObject);
            Destroy(gameObject, 0.3f);
        }
    }
}
