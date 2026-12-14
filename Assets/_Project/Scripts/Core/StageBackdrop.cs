using UnityEngine;

namespace Obydzennik
{
    public sealed class StageBackdrop : MonoBehaviour
    {
        [SerializeField] private Sprite sprite;

        public Sprite Sprite => sprite;
    }
}