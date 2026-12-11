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
        }

        [SerializeField] private WardrobeCatalog catalog;
        [SerializeField] private List<Layer> layers = new();

        private readonly Dictionary<WardrobeSlot, WardrobeItem> preview = new();

        private void OnEnable()
        {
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
            foreach (var layer in layers)
            {
                if (layer.image == null) continue;
                var item = preview.TryGetValue(layer.slot, out var tried) ? tried : Wardrobe.Equipped(catalog, layer.slot);
                if (item == null) continue;
                if (item.sprite != null) layer.image.sprite = item.sprite;
                layer.image.color = item.tint;
                layer.image.enabled = layer.image.sprite != null;
            }
        }
    }
}
