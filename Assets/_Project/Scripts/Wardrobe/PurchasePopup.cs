using UnityEngine;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class PurchasePopup : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform panel;
        [SerializeField] private HeroineView heroine;
        [SerializeField] private Button equipButton;
        [SerializeField] private Button moreButton;
        [SerializeField] private ParticleSystem celebration;

        private WardrobeItem item;

        public bool IsOpen => group.blocksRaycasts;

        private void Awake()
        {
            Panels.HideInstant(group);
            equipButton.onClick.AddListener(Equip);
            moreButton.onClick.AddListener(Close);
        }

        public void Show(WardrobeItem bought)
        {
            item = bought;
            heroine.ClearPreview();
            heroine.Preview(bought);
            Panels.Open(group, panel, 0.35f);
            if (celebration != null) celebration.Play();
            AudioManager.PlaySfx(Sfx.Purchase);
            Juice.Vibrate();
        }

        public void Close()
        {
            Panels.Close(group);
            AudioManager.PlaySfx(Sfx.Tap);
        }

        private void Equip()
        {
            Wardrobe.Equip(item);
            AudioManager.PlaySfx(Sfx.Equip);
            Panels.Close(group);
        }
    }
}
