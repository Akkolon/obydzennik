using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class BackdropTransition : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer background;
        [SerializeField] private RectTransform curtain;
        [SerializeField] private GameObject[] hideOnChange;
        [SerializeField, Min(0.1f)] private float coverDuration = 0.6f;
        [SerializeField, Min(0f)] private float holdDuration = 0.25f;
        [SerializeField, Min(0.1f)] private float revealDuration = 0.6f;

        public IEnumerator Play(Sprite next)
        {
            if (next == null || background.sprite == next) yield break;

            var parent = (RectTransform)curtain.parent;
            curtain.gameObject.SetActive(true);
            var offset = (parent.rect.width + curtain.rect.width) * 0.5f;
            curtain.anchoredPosition = new Vector2(offset, 0f);

            yield return curtain.DOAnchorPosX(0f, coverDuration)
                .SetEase(Ease.InOutCubic)
                .SetLink(curtain.gameObject)
                .WaitForCompletion();

            background.sprite = next;
            foreach (var target in hideOnChange)
            {
                if (target != null) target.SetActive(false);
            }

            yield return new WaitForSeconds(holdDuration);

            yield return curtain.DOAnchorPosX(-offset, revealDuration)
                .SetEase(Ease.InOutCubic)
                .SetLink(curtain.gameObject)
                .WaitForCompletion();

            curtain.gameObject.SetActive(false);
        }
    }
}