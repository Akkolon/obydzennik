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
        [SerializeField] private MapPathRenderer pathRenderer;
        [SerializeField] private List<LevelNode> nodes = new();
        [SerializeField] private RectTransform heroine;
        [SerializeField] private RectTransform mascot;
        [SerializeField] private Vector2 heroineOffset = new(-95f, 30f);
        [SerializeField] private Vector2 mascotOffset = new(115f, -30f);
        [SerializeField, Min(50f)] private float runSpeed = 700f;
        [SerializeField] private Animator heroineAnimator;
        [SerializeField] private Animator mascotAnimator;
        [SerializeField] private string runParameter = "Run";
        [SerializeField, Min(0.1f)] private float followSharpness = 6f;

        [Header("Карточка уровня (появляется при клике)")]
        [SerializeField] private RectTransform levelPopup;
        [SerializeField] private TMP_Text popupTitleText;
        [SerializeField] private TMP_Text popupRewardText;
        [SerializeField] private Button popupPlayButton;
        [SerializeField] private Vector2 popupOffset = new(0f, -310f);

        [Header("Нижняя панель и окна")]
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
        private int currentAvailableIndex;
        private bool running;
        private bool starting;

        private void Start()
        {
            if (playButton != null) playButton.onClick.AddListener(OnBottomHomeClicked);
            if (popupPlayButton != null) popupPlayButton.onClick.AddListener(StartSelected);
            if (kufarButton != null) kufarButton.onClick.AddListener(() => { if (kufar != null) kufar.Open(); });
            if (settingsButton != null) settingsButton.onClick.AddListener(() => { if (settings != null) settings.Open(); });

            if (heroine != null) heroine.gameObject.SetActive(false);
            if (mascot != null) mascot.gameObject.SetActive(true);
            if (levelPopup != null) levelPopup.gameObject.SetActive(false);

            AudioManager.PlayMusic(music);
            if (nodes.Count == 0) return;

            catalog = GameManager.Instance != null ? GameManager.Instance.Catalog : null;
            var levelCount = catalog != null ? catalog.Count : 0;
            var lastCompleted = SaveSystem.LastCompletedIndex;
            var maxIndex = Mathf.Max(0, Mathf.Min(nodes.Count, Mathf.Max(levelCount, 1)) - 1);

            for (var i = 0; i < nodes.Count; i++)
            {
                if (nodes[i] == null) continue;
                var data = i < levelCount ? catalog.Get(i) : null;
                var state = data == null || !SaveSystem.IsUnlocked(i)
                    ? LevelNode.State.Locked
                    : SaveSystem.IsCompleted(i) ? LevelNode.State.Completed : LevelNode.State.Available;
                nodes[i].Setup(i, state, null, OnNodeClicked);
            }

            if (pathRenderer != null) pathRenderer.SetProgress(lastCompleted);

            standing = Mathf.Clamp(lastCompleted, 0, maxIndex);
            currentAvailableIndex = Mathf.Clamp(lastCompleted + 1, 0, maxIndex);
            if (nodes[currentAvailableIndex] != null && nodes[currentAvailableIndex].CurrentState == LevelNode.State.Locked)
                currentAvailableIndex = standing;

            Select(currentAvailableIndex, false);
            PlaceCharacters(currentAvailableIndex);
            standing = currentAvailableIndex;

            Canvas.ForceUpdateCanvases();
            ScrollTo(nodes[selected].Rect.anchoredPosition.y);
        }

        private void Update()
        {
            if (!running || scroll == null || mascot == null) return;
            var target = TargetNormalized(mascot.anchoredPosition.y);
            scroll.verticalNormalizedPosition = Mathf.Lerp(scroll.verticalNormalizedPosition, target, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
        }

        private bool OverlayOpen => (kufar != null && kufar.IsOpen) || (settings != null && settings.IsOpen);

        private void OnNodeClicked(int index)
        {
            if (running || starting || OverlayOpen || index < 0 || index >= nodes.Count) return;
            var node = nodes[index];
            if (node == null) return;

            if (node.CurrentState == LevelNode.State.Locked)
            {
                node.ShakeLocked();
                return;
            }

            AudioManager.PlaySfx(Sfx.Tap);
            Select(index, false);

            if (index == standing)
            {
                ShowPopup(index);
            }
            else
            {
                if (levelPopup != null) levelPopup.gameObject.SetActive(false);
                RunTo(index, () => ShowPopup(index));
            }
        }

        private void OnBottomHomeClicked()
        {
            if (running || starting || OverlayOpen || nodes.Count == 0) return;
            AudioManager.PlaySfx(Sfx.Tap);

            var target = currentAvailableIndex;
            Select(target, false);

            if (target == standing)
            {
                ScrollToSmooth(nodes[target].Rect.anchoredPosition.y);
                ShowPopup(target);
            }
            else
            {
                if (levelPopup != null) levelPopup.gameObject.SetActive(false);
                RunTo(target, () => ShowPopup(target));
            }
        }

        private void StartSelected()
        {
            if (running || starting || OverlayOpen || nodes.Count == 0) return;
            AudioManager.PlaySfx(Sfx.Tap);
            starting = true;
            if (GameManager.Instance != null) GameManager.Instance.StartLevel(selected);
            else Debug.LogWarning("LevelMap: нет GameManager — запусти игру со сцены Boot.");
        }

        private void Select(int index, bool openPopup)
        {
            selected = index;
            for (var i = 0; i < nodes.Count; i++)
            {
                if (nodes[i] != null) nodes[i].SetSelected(i == index);
            }
            if (playLabel != null) playLabel.SetKey("map.play", index + 1);
            if (openPopup) ShowPopup(index);
        }

        private void ShowPopup(int index)
        {
            if (levelPopup == null || index < 0 || index >= nodes.Count || nodes[index] == null) return;

            levelPopup.gameObject.SetActive(true);
            levelPopup.anchoredPosition = nodes[index].Rect.anchoredPosition + popupOffset;

            if (popupTitleText != null)
                popupTitleText.text = $"Level {index + 1}";

            if (popupRewardText != null)
                popupRewardText.text = "+ 20 клубков";
        }

        private void RunTo(int target, Action onArrive)
        {
            running = true;
            SetRunning(mascotAnimator, true);
            DOTween.Kill(mascot);

            var step = target > standing ? 1 : -1;
            var mascotSequence = DOTween.Sequence().SetLink(gameObject).SetTarget(mascot);
            var previous = nodes[standing].Rect.anchoredPosition;

            for (var i = standing + step; i != target + step; i += step)
            {
                var point = nodes[i].Rect.anchoredPosition;
                var duration = Vector2.Distance(previous, point) / runSpeed;
                mascotSequence.Append(mascot.DOAnchorPos(point + mascotOffset, duration).SetEase(Ease.Linear));
                previous = point;
            }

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
            if (index < 0 || index >= nodes.Count || nodes[index] == null) return;
            var point = nodes[index].Rect.anchoredPosition;
            if (heroine != null) heroine.anchoredPosition = point + heroineOffset;
            if (mascot != null) mascot.anchoredPosition = point + mascotOffset;
        }

        private void ScrollTo(float y)
        {
            if (scroll != null) scroll.verticalNormalizedPosition = TargetNormalized(y);
        }

        private void ScrollToSmooth(float y)
        {
            if (scroll == null) return;
            DOTween.To(() => scroll.verticalNormalizedPosition, v => scroll.verticalNormalizedPosition = v, TargetNormalized(y), 0.35f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject);
        }

        private float TargetNormalized(float y)
        {
            if (scroll == null || scroll.content == null || scroll.viewport == null) return 0f;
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
