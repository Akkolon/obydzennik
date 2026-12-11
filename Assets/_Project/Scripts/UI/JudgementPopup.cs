using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Obydzennik
{
    public sealed class JudgementPopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private string perfectKey = "judge.perfect";
        [SerializeField] private string goodKey = "judge.good";
        [SerializeField] private string missKey = "judge.miss";
        [SerializeField] private Color perfectColor = new(1f, 0.85f, 0.3f);
        [SerializeField] private Color goodColor = Color.white;
        [SerializeField] private Color missColor = new(0.9f, 0.3f, 0.3f);

        private Sequence sequence;
        private Vector3 baseScale;

        private void Awake()
        {
            baseScale = transform.localScale;
            label.alpha = 0f;
        }

        public void Show(Judgement judgement)
        {
            sequence.KillSafe();
            label.text = Loc.Get(judgement switch
            {
                Judgement.Perfect => perfectKey,
                Judgement.Good => goodKey,
                _ => missKey
            });
            label.color = judgement switch
            {
                Judgement.Perfect => perfectColor,
                Judgement.Good => goodColor,
                _ => missColor
            };
            label.alpha = 1f;
            transform.localScale = baseScale * 0.7f;
            var shake = judgement == Judgement.Miss ? 12f : 0f;
            sequence = DOTween.Sequence()
                .SetLink(gameObject)
                .Append(transform.DOScale(baseScale, 0.15f).SetEase(Ease.OutBack))
                .Join(transform.DOPunchRotation(new Vector3(0f, 0f, shake), 0.25f, 10, 0.5f))
                .AppendInterval(0.25f)
                .Append(DOTween.To(() => label.alpha, a => label.alpha = a, 0f, 0.25f));
        }

        public void Hide()
        {
            sequence.KillSafe();
            label.alpha = 0f;
        }
    }
}
