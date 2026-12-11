using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class LevelMap : MonoBehaviour
    {
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private List<LevelNode> nodes = new();
        [SerializeField] private RectTransform heroine;
        [SerializeField] private RectTransform mascot;
        [SerializeField] private Vector2 heroineOffset = new(-70f, 60f);
        [SerializeField] private Vector2 mascotOffset = new(70f, 60f);
        [SerializeField, Min(50f)] private float runSpeed = 700f;
        [SerializeField, Min(0f)] private float mascotDelay = 0.15f;
        [SerializeField] private Animator heroineAnimator;
        [SerializeField] private Animator mascotAnimator;
        [SerializeField] private string runParameter = "Run";
        [SerializeField, Min(0.1f)] private float followSharpness = 6f;
        [SerializeField] private LevelStartPopup popup;
        [SerializeField] private TMP_Text coinsLabel;
        [SerializeField] private AudioClip music;

        private LevelCatalog catalog;
        private int standing;
        private bool running;

        private void Start()
        {
            if (nodes.Count == 0) return;
            catalog = GameManager.Instance != null ? GameManager.Instance.Catalog : null;
            var levelCount = catalog != null ? catalog.Count : 0;
            var lastCompleted = SaveSystem.LastCompletedIndex;

            for (var i = 0; i < nodes.Count; i++)
            {
                var data = i < levelCount ? catalog.Get(i) : null;
                var state = data == null || !SaveSystem.IsUnlocked(i)
                    ? LevelNode.State.Locked
                    : i <= lastCompleted ? LevelNode.State.Completed : LevelNode.State.Current;
                nodes[i].Setup(i, state, SaveSystem.GetStars(i), data != null ? data.disasterIcon : null, OnNodeClicked);
            }

            standing = Mathf.Clamp(lastCompleted, 0, Mathf.Max(0, nodes.Count - 1));
            PlaceCharacters(standing);
            Canvas.ForceUpdateCanvases();
            ScrollTo(nodes[standing].Rect.anchoredPosition.y);
            if (coinsLabel != null) coinsLabel.text = SaveSystem.Coins.ToString();
            AudioManager.PlayMusic(music);
        }

        private void Update()
        {
            if (!running) return;
            var target = TargetNormalized(heroine.anchoredPosition.y);
            scroll.verticalNormalizedPosition = Mathf.Lerp(scroll.verticalNormalizedPosition, target, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
        }

        private void OnNodeClicked(int index)
        {
            if (running || popup.IsOpen) return;
            var node = nodes[index];
            if (node.CurrentState == LevelNode.State.Locked)
            {
                node.ShakeLocked();
                return;
            }

            AudioManager.PlaySfx(Sfx.Tap);
            var data = catalog != null && index < catalog.Count ? catalog.Get(index) : null;
            if (index == standing) popup.Show(index, data);
            else RunTo(index, () => popup.Show(index, data));
        }

        private void RunTo(int target, Action onArrive)
        {
            running = true;
            SetRunning(heroineAnimator, true);
            SetRunning(mascotAnimator, true);

            var step = target > standing ? 1 : -1;
            var heroSequence = DOTween.Sequence().SetLink(gameObject);
            var mascotSequence = DOTween.Sequence().SetLink(gameObject).SetDelay(mascotDelay);
            var previous = nodes[standing].Rect.anchoredPosition;
            for (var i = standing + step; i != target + step; i += step)
            {
                var point = nodes[i].Rect.anchoredPosition;
                var duration = Vector2.Distance(previous, point) / runSpeed;
                heroSequence.Append(heroine.DOAnchorPos(point + heroineOffset, duration).SetEase(Ease.Linear));
                mascotSequence.Append(mascot.DOAnchorPos(point + mascotOffset, duration).SetEase(Ease.Linear));
                previous = point;
            }

            heroSequence.OnComplete(() => SetRunning(heroineAnimator, false));
            mascotSequence.OnComplete(() =>
            {
                SetRunning(mascotAnimator, false);
                standing = target;
                running = false;
                onArrive?.Invoke();
            });
        }

        private void PlaceCharacters(int index)
        {
            var point = nodes[index].Rect.anchoredPosition;
            heroine.anchoredPosition = point + heroineOffset;
            mascot.anchoredPosition = point + mascotOffset;
        }

        private void ScrollTo(float y) => scroll.verticalNormalizedPosition = TargetNormalized(y);

        private float TargetNormalized(float y)
        {
            var content = scroll.content.rect.height;
            var viewport = scroll.viewport.rect.height;
            if (content <= viewport) return 0f;
            return Mathf.Clamp01((y - viewport * 0.5f) / (content - viewport));
        }

        private void SetRunning(Animator animator, bool value)
        {
            if (animator != null && !string.IsNullOrWhiteSpace(runParameter)) animator.SetBool(runParameter, value);
        }
    }
}
