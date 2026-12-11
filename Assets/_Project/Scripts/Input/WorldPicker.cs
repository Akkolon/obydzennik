using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    public static class WorldPicker
    {
        private static readonly List<Collider2D> Hits = new();
        private static readonly ContactFilter2D Filter = ContactFilter2D.noFilter;

        public static Vector3 ToWorld(Vector2 screen, Camera camera = null)
        {
            var cam = camera != null ? camera : Camera.main;
            var point = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            point.z = 0f;
            return point;
        }

        public static bool TryPickTop(Vector2 screen, out Collider2D top)
        {
            top = null;
            Hits.Clear();
            if (Physics2D.OverlapPoint(ToWorld(screen), Filter, Hits) == 0) return false;

            var bestLayer = int.MinValue;
            var bestOrder = int.MinValue;
            foreach (var hit in Hits)
            {
                var renderer = hit.GetComponentInChildren<SpriteRenderer>();
                var layer = renderer != null ? SortingLayer.GetLayerValueFromID(renderer.sortingLayerID) : int.MinValue;
                var order = renderer != null ? renderer.sortingOrder : int.MinValue;
                if (top != null && (layer < bestLayer || (layer == bestLayer && order <= bestOrder))) continue;
                top = hit;
                bestLayer = layer;
                bestOrder = order;
            }

            return top != null;
        }
    }
}
