using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    public sealed class TowelView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer rowPrefab;
        [SerializeField, Min(0.1f)] private float width = 1.2f;
        [SerializeField, Min(0.1f)] private float height = 4f;

        private readonly List<SpriteRenderer> rows = new();

        public void Apply(IReadOnlyList<Color> colors)
        {
            foreach (var row in rows)
            {
                if (row != null) Destroy(row.gameObject);
            }

            rows.Clear();
            if (colors == null || colors.Count == 0) return;

            var rowHeight = height / colors.Count;
            for (var i = 0; i < colors.Count; i++)
            {
                var row = Instantiate(rowPrefab, transform);
                row.drawMode = SpriteDrawMode.Sliced;
                row.size = new Vector2(width, rowHeight);
                row.color = colors[i];
                row.transform.localPosition = new Vector3(0f, height * 0.5f - rowHeight * (i + 0.5f), 0f);
                rows.Add(row);
            }
        }
    }
}
