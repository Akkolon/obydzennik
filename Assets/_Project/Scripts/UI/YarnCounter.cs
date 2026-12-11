using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Obydzennik
{
    public sealed class YarnCounter : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private Transform punchTarget;

        private int shown = -1;

        private void OnEnable()
        {
            SaveSystem.YarnChanged += OnChanged;
            shown = SaveSystem.Yarn;
            label.text = shown.ToString();
        }

        private void OnDisable() => SaveSystem.YarnChanged -= OnChanged;

        private void OnChanged(int value)
        {
            if (value == shown) return;
            shown = value;
            label.text = value.ToString();
            var target = punchTarget != null ? punchTarget : transform;
            target.DOComplete();
            target.DOPunchScale(Vector3.one * 0.15f, 0.25f, 6, 0.5f).SetLink(gameObject).SetUpdate(true);
        }
    }
}
