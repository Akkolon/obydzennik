using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class TowelProgress : MonoBehaviour
    {
        [SerializeField] private Image[] cells;
        [SerializeField] private Sprite[] pieces;
        [SerializeField] private Color revealedColor = Color.white;
        [SerializeField] private Color hiddenColor = new(1f, 1f, 1f, 0f);

        public int Revealed { get; private set; }

        public void ResetProgress()
        {
            Revealed = 0;
            for (var i = 0; i < cells.Length; i++)
            {
                cells[i].DOKill();
                if (pieces is { Length: > 0 }) cells[i].sprite = pieces[i % pieces.Length];
                cells[i].color = hiddenColor;
                cells[i].rectTransform.localScale = Vector3.one;
            }
        }

        public void Reveal(bool instant)
        {
            if (Revealed >= cells.Length) return;
            var cell = cells[Revealed++];
            if (instant)
            {
                cell.color = revealedColor;
                return;
            }

            AudioManager.PlaySfx(Sfx.TowelPiece);
            cell.rectTransform.localScale = Vector3.one * 1.6f;
            DOTween.Sequence()
                .SetLink(cell.gameObject)
                .Append(cell.DOColor(revealedColor, 0.3f))
                .Join(cell.rectTransform.DOScale(1f, 0.35f).SetEase(Ease.OutBack));
        }
    }
}
