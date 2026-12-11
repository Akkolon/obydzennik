using System;
using System.Collections.Generic;
using DG.Tweening;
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

        [Header("Интерфейс")]
        [SerializeField] private Button playButton;
        [SerializeField] private LocalizedText playLabel;
        [SerializeField] private Button kufarButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private KufarScreen kufar;
        [SerializeField] private SettingsPanel settings;
        [SerializeField] private AudioClip music;

        private LevelCatalog catalog;
        private int standing;
        private int selected;
        private bool running;
        private bool starting;

        private void Start()
        {
            playButton.onClick.AddListener(OnPlay);
            if (kufarButton != null) kufarButton.onClick.AddListener(() => kufar.Open());
            if (settingsButton != null) settingsButton.onClick.AddListener(() => settings.Open());
            AudioManager.PlayMusic(music);
            if (nodes.Count == 0) return;

            catalog = GameManager.Instance != null ? GameManager.Instance.Catalog : null;
            var levelCount = catalog != null ? catalog.Count : 0;
            var lastCompleted = SaveSystem.LastCompletedIndex;
            var maxIndex = Mathf.Max(0, Mathf.Min(nodes.Count, Mathf.Max(levelCount, 1)) - 1);

            for (var i = 0; i < nodes.Count; i++)
            {
                var data = i < levelCount ? catalog.Get(i) : null;
                var state = data == null || !SaveSystem.IsUnlocked(i)
                    ? LevelNode.State.Locked
                    : SaveSystem.IsCompleted(i) ? LevelNode.State.Completed : LevelNode.State.Available;
                nodes[i].Setup(i, state, data != null ? data.disasterIcon : null, OnNodeClicked);
            }

            standing = Mathf.Clamp(lastCompleted, 0, maxIndex);
            Select(Mathf.Clamp(lastCompleted + 1, 0, maxIndex));
            PlaceCharacters(standing);
            Canvas.ForceUpdateCanvases();
            ScrollTo(nodes[selected].Rect.anchoredPosition.y);
        }

        private void Update()
        {
            if (!running) return;
            var target = TargetNormalized(heroine.anchoredPosition.y);
            scroll.verticalNormalizedPosition = Mathf.Lerp(scroll.verticalNormalizedPosition, target, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
        }

        private bool OverlayOpen => (kufar != null && kufar.IsOpen) || (settings != null && settings.IsOpen);

        private void OnNodeClicked(int index)
        {
            if (running || starting || OverlayOpen) return;
            var node = nodes[index];
            if (node.CurrentState == LevelNode.State.Locked)
            {
                node.ShakeLocked();
                return;
            }

            AudioManager.PlaySfx(Sfx.Tap);
            Select(index);
            if (index != standing) RunTo(index, null);
        }

        private void OnPlay()
        {
            if (running || starting || OverlayOpen || nodes.Count == 0) return;
            AudioManager.PlaySfx(Sfx.Tap);
            if (selected == standing) StartSelected();
            else RunTo(selected, StartSelected);
        }

        private void StartSelected()
        {
            starting = true;
            if (GameManager.Instance != null) GameManager.Instance.StartLevel(selected);
            else Debug.LogWarning("LevelMap: нет GameManager — запусти игру со сцены Boot.");
        }

        private void Select(int index)
        {
            selected = index;
            for (var i = 0; i < nodes.Count; i++) nodes[i].SetSelected(i == index);
            if (playLabel != null) playLabel.SetKey("map.play", index + 1);
        }

        private void RunTo(int target, Action onArrive)
        {
            running = true;
            SetRunning(heroineAnimator, true);
            SetRunning(mascotAnimator, true);
            DOTween.Kill(heroine);
            DOTween.Kill(mascot);

            var step = target > standing ? 1 : -1;
            var heroSequence = DOTween.Sequence().SetLink(gameObject).SetTarget(heroine);
            var mascotSequence = DOTween.Sequence().SetLink(gameObject).SetTarget(mascot).SetDelay(mascotDelay);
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
