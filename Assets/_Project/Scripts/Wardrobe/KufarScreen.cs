using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class KufarScreen : MonoBehaviour
    {
        [Serializable]
        private sealed class Tab
        {
            public WardrobeSlot slot;
            public Button button;
            public Image background;
            public TMP_Text label;
        }

        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform panel;
        [SerializeField] private WardrobeCatalog catalog;
        [SerializeField] private HeroineView preview;
        [SerializeField] private Button backButton;
        [SerializeField] private List<Tab> tabs = new();
        [SerializeField] private Transform grid;
        [SerializeField] private KufarItemView itemPrefab;
        [SerializeField] private Button actionButton;
        [SerializeField] private Image actionBackground;
        [SerializeField] private LocalizedText actionLabel;
        [SerializeField] private PurchasePopup purchasePopup;

        [Header("Цвета")]
        [SerializeField] private Color tabNormal = Color.white;
        [SerializeField] private Color tabSelected = new(0.72f, 0.13f, 0.11f);
        [SerializeField] private Color tabLabelNormal = new(0.11f, 0.11f, 0.1f);
        [SerializeField] private Color tabLabelSelected = Color.white;
        [SerializeField] private Color actionEnabled = new(0.72f, 0.13f, 0.11f);
        [SerializeField] private Color actionDisabled = new(0.62f, 0.62f, 0.62f);

        private readonly List<KufarItemView> views = new();
        private WardrobeSlot currentSlot;
        private WardrobeItem selected;

        public event Action Closed;

        public bool IsOpen => group.blocksRaycasts;

        private void Awake()
        {
            Panels.HideInstant(group);
            backButton.onClick.AddListener(Close);
            actionButton.onClick.AddListener(OnAction);
            foreach (var tab in tabs)
            {
                var slot = tab.slot;
                tab.button.onClick.AddListener(() =>
                {
                    AudioManager.PlaySfx(Sfx.Tap);
                    SelectTab(slot);
                });
            }
        }

        private void OnEnable()
        {
            Wardrobe.Changed += RefreshAll;
            SaveSystem.YarnChanged += OnYarnChanged;
        }

        private void OnDisable()
        {
            Wardrobe.Changed -= RefreshAll;
            SaveSystem.YarnChanged -= OnYarnChanged;
        }

        private void Update()
        {
            if (!IsOpen) return;
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame) return;
            if (purchasePopup != null && purchasePopup.IsOpen) purchasePopup.Close();
            else Close();
        }

        public void Open()
        {
            Panels.Open(group, panel);
            AudioManager.PlaySfx(Sfx.PopupOpen);
            SelectTab(tabs.Count > 0 ? tabs[0].slot : WardrobeSlot.Hair);
        }

        public void Close()
        {
            if (!IsOpen) return;
            preview.ClearPreview();
            Panels.Close(group);
            AudioManager.PlaySfx(Sfx.Tap);
            Closed?.Invoke();
        }

        private void SelectTab(WardrobeSlot slot)
        {
            currentSlot = slot;
            foreach (var view in views)
            {
                if (view != null) Destroy(view.gameObject);
            }

            views.Clear();
            foreach (var item in catalog.ItemsFor(slot))
            {
                var view = Instantiate(itemPrefab, grid);
                view.Setup(item, OnItemClicked);
                views.Add(view);
            }

            selected = Wardrobe.Equipped(catalog, slot);
            preview.ClearPreview();
            RefreshAll();
        }

        private void OnItemClicked(KufarItemView view)
        {
            selected = view.Item;
            AudioManager.PlaySfx(Sfx.Tap);
            if (selected.IsFree && !Wardrobe.IsEquipped(catalog, selected))
            {
                Wardrobe.Equip(selected);
                AudioManager.PlaySfx(Sfx.Equip);
            }

            preview.Preview(selected);
            RefreshAll();
        }

        private void OnAction()
        {
            if (selected == null) return;
            if (Wardrobe.IsOwned(selected))
            {
                Wardrobe.Equip(selected);
                AudioManager.PlaySfx(Sfx.Equip);
                return;
            }

            if (!Wardrobe.TryBuy(selected))
            {
                AudioManager.PlaySfx(Sfx.Error);
                return;
            }

            if (purchasePopup != null) purchasePopup.Show(selected);
            else Wardrobe.Equip(selected);
        }

        private void OnYarnChanged(int value) => RefreshAll();

        private void RefreshAll()
        {
            if (!IsOpen && views.Count == 0) return;
            foreach (var tab in tabs)
            {
                var active = tab.slot == currentSlot;
                if (tab.background != null) tab.background.color = active ? tabSelected : tabNormal;
                if (tab.label != null) tab.label.color = active ? tabLabelSelected : tabLabelNormal;
            }

            foreach (var view in views)
            {
                view.Refresh(Wardrobe.IsEquipped(catalog, view.Item), Wardrobe.IsOwned(view.Item), view.Item == selected);
            }

            RefreshAction();
        }

        private void RefreshAction()
        {
            actionButton.gameObject.SetActive(selected != null);
            if (selected == null) return;

            bool enabled;
            if (Wardrobe.IsEquipped(catalog, selected))
            {
                actionLabel.SetKey("kufar.action.equipped");
                enabled = false;
            }
            else if (Wardrobe.IsOwned(selected))
            {
                actionLabel.SetKey("kufar.action.equip");
                enabled = true;
            }
            else if (Wardrobe.Missing(selected) > 0)
            {
                actionLabel.SetKey("kufar.action.need", Wardrobe.Missing(selected));
                enabled = false;
            }
            else
            {
                actionLabel.SetKey("kufar.action.buy", selected.price);
                enabled = true;
            }

            actionButton.interactable = enabled;
            if (actionBackground != null) actionBackground.color = enabled ? actionEnabled : actionDisabled;
        }
    }
}
