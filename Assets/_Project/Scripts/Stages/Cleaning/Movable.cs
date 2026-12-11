using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class Movable : MonoBehaviour
    {
        [SerializeField] private Vector3 shiftOffset = new(1.5f, 0f, 0f);
        [SerializeField, Min(0.05f)] private float duration = 0.35f;
        [SerializeField] private List<Clutter> hidden = new();

        public bool Shifted { get; private set; }
        public float Duration => duration;
        public IReadOnlyList<Clutter> Hidden => hidden;

        public void Shift()
        {
            if (Shifted) return;
            Shifted = true;
            AudioManager.PlaySfx(Sfx.FurnitureMove);
            transform.DOMove(transform.position + shiftOffset, duration).SetEase(Ease.OutBack).SetLink(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            var target = transform.position + shiftOffset;
            Gizmos.DrawLine(transform.position, target);
            Gizmos.DrawWireSphere(target, 0.15f);
        }
    }
}
