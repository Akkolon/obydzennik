using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Obydzennik
{
    [ExecuteAlways]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MapPathRenderer : MaskableGraphic
    {
        [Header("Точки пути (узлы уровней)")]
        [SerializeField] private List<RectTransform> nodes = new();

        [Header("Геометрия тропинки")]
        [SerializeField, Min(10f)] private float pathWidth = 105f;
        [SerializeField, Range(0f, 1.5f)] private float curveIntensity = 0.55f;
        [SerializeField, Range(8, 48)] private int segmentsPerSpan = 24;
        [SerializeField, Min(0f)] private float startTailLength = 260f;
        [SerializeField, Min(0f)] private float endTailLength = 320f;

        [Header("Цвета как на макете")]
        [SerializeField] private Color completedColor = new(0.404f, 0.702f, 0.337f, 1f); // #67B356 зелёный
        [SerializeField] private Color remainingColor = new(0.812f, 0.827f, 0.816f, 1f); // #CFD3D0 серый

        private int greenUpToNodeIndex;

        public void SetNodes(List<RectTransform> nodeRects)
        {
            nodes = nodeRects;
            SetVerticesDirty();
        }

        public void SetProgress(int lastCompletedNodeIndex)
        {
            greenUpToNodeIndex = lastCompletedNodeIndex;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (nodes == null || nodes.Count < 2) return;

            var valid = new List<Vector2>(nodes.Count);
            for (var i = 0; i < nodes.Count; i++)
            {
                if (nodes[i] != null) valid.Add(nodes[i].anchoredPosition);
            }
            if (valid.Count < 2) return;

            // В режиме редактора (до запуска Play) показываем зелёным путь до 2-го узла как на макете
            var progressIndex = Application.isPlaying ? greenUpToNodeIndex : Mathf.Min(1, valid.Count - 2);

            var points = new List<Vector2>();
            var colors = new List<Color>();

            // Нижний хвостик дороги, уходящий вниз за экран
            if (startTailLength > 1f)
            {
                var dir = (valid[1] - valid[0]).normalized;
                var tailStart = valid[0] - new Vector2(-dir.x * 0.4f, 1f).normalized * startTailLength;
                AddCurveSegment(points, colors, tailStart, valid[0], progressIndex >= 0 ? completedColor : remainingColor);
            }

            // Основные пролёты между домами
            for (var i = 0; i < valid.Count - 1; i++)
            {
                var segColor = i <= progressIndex ? completedColor : remainingColor;
                AddCurveSegment(points, colors, valid[i], valid[i + 1], segColor);
            }

            // Верхний хвостик дороги за последним домом
            if (endTailLength > 1f)
            {
                var last = valid[valid.Count - 1];
                var prev = valid[valid.Count - 2];
                var dir = (last - prev).normalized;
                var tailEnd = last + new Vector2(dir.x * 0.3f, 1f).normalized * endTailLength;
                AddCurveSegment(points, colors, last, tailEnd, remainingColor);
            }

            BuildRibbon(vh, points, colors);
        }

        private void AddCurveSegment(List<Vector2> outPoints, List<Color> outColors, Vector2 a, Vector2 b, Color segColor)
        {
            var dy = Mathf.Abs(b.y - a.y) * curveIntensity;
            // Вертикальные касательные создают плавную S-образную дугу между домами
            var p1 = a + new Vector2(0f, dy);
            var p2 = b - new Vector2(0f, dy);

            for (var s = 0; s <= segmentsPerSpan; s++)
            {
                if (s == 0 && outPoints.Count > 0) continue;
                var t = s / (float)segmentsPerSpan;
                outPoints.Add(EvaluateCubic(a, p1, p2, b, t));
                outColors.Add(segColor);
            }
        }

        private static Vector2 EvaluateCubic(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
        {
            var u = 1f - t;
            return u * u * u * p0
                 + 3f * u * u * t * p1
                 + 3f * u * t * t * p2
                 + t * t * t * p3;
        }

        private void BuildRibbon(VertexHelper vh, List<Vector2> pts, List<Color> cols)
        {
            if (pts.Count < 2) return;
            var halfWidth = pathWidth * 0.5f;

            for (var i = 0; i < pts.Count; i++)
            {
                Vector2 tangent;
                if (i == 0) tangent = (pts[1] - pts[0]).normalized;
                else if (i == pts.Count - 1) tangent = (pts[i] - pts[i - 1]).normalized;
                else tangent = (pts[i + 1] - pts[i - 1]).normalized;

                if (tangent.sqrMagnitude < 0.0001f) tangent = Vector2.up;
                var normal = new Vector2(-tangent.y, tangent.x) * halfWidth;

                var vLeft = pts[i] + normal;
                var vRight = pts[i] - normal;
                var c = cols[i];

                vh.AddVert(vLeft, c, Vector2.zero);
                vh.AddVert(vRight, c, Vector2.right);

                if (i > 0)
                {
                    var idx = i * 2;
                    vh.AddTriangle(idx - 2, idx - 1, idx);
                    vh.AddTriangle(idx - 1, idx + 1, idx);
                }
            }
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (!Application.isPlaying) SetVerticesDirty();
        }
#endif
    }
}
