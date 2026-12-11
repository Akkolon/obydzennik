using System;
using UnityEngine;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class KufarItemView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField] private LocalizedText label;
        [SerializeField] private GameObject selection;
        [SerializeField] private GameObject priceIcon;

        public WardrobeItem Item { get; private set; }

        public void Setup(WardrobeItem item, Action<KufarItemView> onClick)
        {
            Item = item;
            icon.sprite = item.Icon;
            icon.color = item.tint;
            icon.enabled = icon.sprite != null;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick(this));
        }

        public void Refresh(bool equipped, bool owned, bool selected)
        {
            if (selection != null) selection.SetActive(selected);
            if (priceIcon != null) priceIcon.SetActive(!owned);
            if (equipped) label.SetKey("kufar.item.equipped");
            else if (owned) label.SetKey(Item.IsFree && !Item.isDefault ? "kufar.item.free" : "kufar.item.owned");
            else label.SetKey("kufar.item.price", Item.price);
        }
    }
}
