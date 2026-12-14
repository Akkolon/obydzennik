using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class LevelNode : MonoBehaviour
    {
        public enum State
        {
            Locked,
            Available,
            Completed
        }

        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Image icon;
        [SerializeField] private GameObject lockIcon;
        [SerializeField] private TMP_Text numberLabel;
        [SerializeField] private Sprite lockedSprite;
        [SerializeField] private Sprite availableSprite;
        [SerializeField] private Sprite completedSprite;
        [SerializeField] private GameObject towBonusMark;
        [SerializeField] private GameObject rhythmBonusMark;
        [SerializeField] private GameObject selectionGlow;
        [SerializeField] private RectTransform animatedRoot;

        private Tween pulse;
        private Tween shake;

        public RectTransform Rect => (RectTransform)transform;
        public State CurrentState { get; private set; }

        private RectTransform AnimatedRoot => animatedRoot != null ? animatedRoot : Rect;

        public void Setup(int index, State state, Sprite disasterIcon, Action<int> onClick)
        {
            CurrentState = state;
            if (numberLabel != null) numberLabel.text = (index + 1).ToString();

            if (background != null)
            {
                var targetSprite = state switch
                {
                    State.Locked => lockedSprite,
                    State.Available => availableSprite,
                    _ => completedSprite
                };
                if (targetSprite != null) background.sprite = targetSprite;
            }

            if (icon != null)
            {
                icon.sprite = disasterIcon;
                icon.enabled = disasterIcon != null && state != State.Locked;
                icon.gameObject.SetActive(disasterIcon != null && state != State.Locked);
            }

            if (lockIcon != null) lockIcon.SetActive(false); // На макете замков нет, закрытый уровень — серый домик
            if (towBonusMark != null) towBonusMark.SetActive(SaveSystem.HasTowBonus(index));
            if (rhythmBonusMark != null) rhythmBonusMark.SetActive(SaveSystem.HasRhythmBonus(index));

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => onClick(index));
            }
            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            pulse.KillSafe();
            AnimatedRoot.localScale = Vector3.one;
            if (selectionGlow != null) selectionGlow.SetActive(selected);
            if (!selected) return;
            pulse = AnimatedRoot.DOScale(1.06f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(gameObject);
        }

        public void ShakeLocked()
        {
            shake.KillSafe(true);
            shake = AnimatedRoot.DOShakeAnchorPos(0.3f, 12f, 20).SetLink(gameObject);
            AudioManager.PlaySfx(Sfx.Error);
        }
    }
}
