using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class HeroineView : MonoBehaviour
    {
        [Serializable]
        private sealed class Layer
        {
            public WardrobeSlot slot;
            public Image image;
            [HideInInspector] public Vector2 basePos;
            [HideInInspector] public Vector3 baseScale;
            [HideInInspector] public bool initialized;
        }

        [SerializeField] private WardrobeCatalog catalog;
        [SerializeField] private List<Layer> layers = new();

        private readonly Dictionary<WardrobeSlot, WardrobeItem> preview = new();

        private void Awake() => CacheBaseTransforms();

        private void CacheBaseTransforms()
        {
            foreach (var layer in layers)
            {
                if (layer.image == null || layer.initialized) continue;
                var rt = layer.image.rectTransform;
                layer.basePos = rt.anchoredPosition;
                layer.baseScale = rt.localScale;
                layer.initialized = true;
            }
        }

        private void OnEnable()
        {
            CacheBaseTransforms();
            Wardrobe.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => Wardrobe.Changed -= Refresh;

        public void Preview(WardrobeItem item)
        {
            if (item == null) return;
            preview[item.slot] = item;
            Refresh();
        }

        public void ClearPreview()
        {
            preview.Clear();
            Refresh();
        }

        public void Refresh()
        {
            if (catalog == null) return;
            CacheBaseTransforms();
            foreach (var layer in layers)
            {
                if (layer.image == null) continue;
                var item = preview.TryGetValue(layer.slot, out var tried) ? tried : Wardrobe.Equipped(catalog, layer.slot);
                if (item == null) continue;
                if (item.sprite != null) layer.image.sprite = item.sprite;
                layer.image.color = item.tint;
                layer.image.enabled = layer.image.sprite != null;

                var rt = layer.image.rectTransform;
                rt.anchoredPosition = layer.basePos + item.offset;
                var sx = item.scale.x <= 0f ? 1f : item.scale.x;
                var sy = item.scale.y <= 0f ? 1f : item.scale.y;
                rt.localScale = new Vector3(layer.baseScale.x * sx, layer.baseScale.y * sy, layer.baseScale.z);

            }
        }
    }
}
