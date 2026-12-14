using System;
using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    public enum WardrobeSlot
    {
        Hair,
        Eyes,
        Top,
        Bottom
    }

    [Serializable]
    public sealed class WardrobeItem
    {
        public string id;
        public WardrobeSlot slot;
        public Sprite sprite;
        public Color tint = Color.white;
        public Sprite icon;
        [Min(0)] public int price;
        public bool isDefault;
        public Vector2 offset;
        public Vector2 scale = Vector2.one;


        public Sprite Icon => icon != null ? icon : sprite;
        public bool IsFree => price <= 0;
    }

    [CreateAssetMenu(menuName = "Obydzennik/Wardrobe Catalog", fileName = "WardrobeCatalog")]
    public sealed class WardrobeCatalog : ScriptableObject
    {
        [SerializeField] private List<WardrobeItem> items = new();

        public IReadOnlyList<WardrobeItem> Items => items;

        public WardrobeItem Find(string id) => string.IsNullOrWhiteSpace(id) ? null : items.Find(i => i.id == id);

        public List<WardrobeItem> ItemsFor(WardrobeSlot slot) => items.FindAll(i => i.slot == slot);

        public WardrobeItem DefaultFor(WardrobeSlot slot) =>
            items.Find(i => i.slot == slot && i.isDefault) ?? items.Find(i => i.slot == slot);

#if UNITY_EDITOR
        public void EditorSetItems(IEnumerable<WardrobeItem> data) => items = new List<WardrobeItem>(data);
#endif
    }
}
