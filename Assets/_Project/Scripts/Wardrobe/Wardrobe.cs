using System;
using UnityEngine;

namespace Obydzennik
{
    public static class Wardrobe
    {
        public static event Action Changed;

        public static bool IsOwned(WardrobeItem item) =>
            item != null && (item.IsFree || item.isDefault || SaveSystem.IsOwned(item.id));

        public static WardrobeItem Equipped(WardrobeCatalog catalog, WardrobeSlot slot)
        {
            if (catalog == null) return null;
            var item = catalog.Find(SaveSystem.GetEquipped(slot));
            return item != null && item.slot == slot && IsOwned(item) ? item : catalog.DefaultFor(slot);
        }

        public static bool IsEquipped(WardrobeCatalog catalog, WardrobeItem item) =>
            item != null && Equipped(catalog, item.slot) == item;

        public static int Missing(WardrobeItem item) => item == null ? 0 : Mathf.Max(0, item.price - SaveSystem.Yarn);

        public static bool TryBuy(WardrobeItem item)
        {
            if (item == null) return false;
            if (IsOwned(item)) return true;
            if (!SaveSystem.TrySpendYarn(item.price)) return false;
            SaveSystem.AddOwned(item.id);
            Changed?.Invoke();
            return true;
        }

        public static void Equip(WardrobeItem item)
        {
            if (!IsOwned(item)) return;
            SaveSystem.SetEquipped(item.slot, item.id);
            Changed?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Changed = null;
    }
}
