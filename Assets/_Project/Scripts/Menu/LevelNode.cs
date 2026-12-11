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
            Current,
            Completed
        }

        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Image icon;
        [SerializeField] private GameObject lockIcon;
        [SerializeField] private TMP_Text numberLabel;
        [SerializeField] private Sprite lockedSprite;
        [SerializeField] private Sprite currentSprite;
        [SerializeField] private Sprite completedSprite;
        [SerializeField] private Image[] stars;
        [SerializeField] private Sprite starOn;
        [SerializeField] private Sprite starOff;
        [SerializeField] private RectTransform shakeTarget;

        private Tween pulse;
        private Tween shake;

        public RectTransform Rect => (RectTransform)transform;
        public State CurrentState { get; private set; }

        public void Setup(int index, State state, int starCount, Sprite disasterIcon, Action<int> onClick)
        {
            CurrentState = state;
            if (numberLabel != null) numberLabel.text = (index + 1).ToString();
            background.sprite = state switch
            {
                State.Locked => lockedSprite,
                State.Current => currentSprite,
                _ => completedSprite
            };

            if (icon != null)
            {
                icon.sprite = disasterIcon;
                icon.enabled = disasterIcon != null && state != State.Locked;
            }

            if (lockIcon != null) lockIcon.SetActive(state == State.Locked);
            for (var i = 0; i < stars.Length; i++)
            {
                stars[i].gameObject.SetActive(state == State.Completed);
                stars[i].sprite = i < starCount ? starOn : starOff;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick(index));

            pulse.KillSafe();
            var target = PulseTarget;
            target.localScale = Vector3.one;
            if (state == State.Current)
            {
                pulse = target.DOScale(1.08f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(gameObject);
            }
        }

        public void ShakeLocked()
        {
            shake.KillSafe(true);
            shake = PulseTarget.DOShakeAnchorPos(0.3f, 12f, 20).SetLink(gameObject);
            AudioManager.PlaySfx(Sfx.Error);
        }

        private RectTransform PulseTarget => shakeTarget != null ? shakeTarget : Rect;
    }
}
