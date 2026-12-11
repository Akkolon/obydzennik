using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public static class Panels
    {
        public static void SetInteractive(CanvasGroup group, bool visible)
        {
            group.blocksRaycasts = visible;
            group.interactable = visible;
        }

        public static void HideInstant(CanvasGroup group)
        {
            group.DOKill();
            group.alpha = 0f;
            SetInteractive(group, false);
        }

        public static Sequence Open(CanvasGroup group, RectTransform panel, float duration = 0.25f)
        {
            group.DOKill();
            SetInteractive(group, true);
            var sequence = DOTween.Sequence()
                .SetLink(group.gameObject)
                .SetUpdate(true)
                .Append(group.DOFade(1f, duration * 0.8f));
            if (panel == null) return sequence;
            panel.DOKill();
            panel.localScale = Vector3.one * 0.85f;
            return sequence.Join(panel.DOScale(1f, duration).SetEase(Ease.OutBack));
        }

        public static Tween Close(CanvasGroup group, float duration = 0.15f)
        {
            group.DOKill();
            SetInteractive(group, false);
            return group.DOFade(0f, duration).SetLink(group.gameObject).SetUpdate(true);
        }
    }
}
