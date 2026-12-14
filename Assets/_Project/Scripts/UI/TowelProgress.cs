using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class TowelProgress : MonoBehaviour
    {
        [SerializeField] private Image fill;
        [SerializeField] private RectTransform handle;
        [SerializeField, Min(1)] private int steps = 6;
        [SerializeField, Range(0f, 0.5f)] private float handleEdge = 0.12f;
        [SerializeField, Min(0.1f)] private float duration = 0.6f;

        private Tween fillTween;

        public int Revealed { get; private set; }

        public void ResetProgress()
        {
            fillTween.KillSafe();
            Revealed = 0;
            SetFill(0f);
        }

        public void Reveal(bool instant)
        {
            if (Revealed >= steps) return;
            Revealed++;
            var target = (float)Revealed / steps;
            fillTween.KillSafe();
            if (instant)
            {
                SetFill(target);
                return;
            }

            AudioManager.PlaySfx(Sfx.TowelPiece);
            fillTween = DOTween.To(() => fill.fillAmount, SetFill, target, duration)
                .SetEase(Ease.InOutSine)
                .SetLink(gameObject);
        }

        private void SetFill(float value)
        {
            fill.fillAmount = value;
            var x = Mathf.Clamp(value, handleEdge, 1f - handleEdge);
            handle.anchorMin = new Vector2(x, 0.5f);
            handle.anchorMax = new Vector2(x, 0.5f);
            handle.anchoredPosition = Vector2.zero;
        }
    }
}
