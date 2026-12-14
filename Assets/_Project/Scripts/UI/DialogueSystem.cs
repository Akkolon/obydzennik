using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Obydzennik
{
    public sealed class DialogueSystem : MonoBehaviour, IPointerClickHandler
    {
        [Serializable]
        private sealed class SpeakerView
        {
            public Speaker speaker;
            public string nameKey;
            public Sprite neutral;
            public Sprite happy;
            public Sprite worried;
            [Min(0f)] public float voiceFrequency = Voice.MascotFrequency;

            public Sprite For(Emotion emotion) => emotion switch
            {
                Emotion.Happy when happy != null => happy,
                Emotion.Worried when worried != null => worried,
                _ => neutral
            };
        }

        [SerializeField] private CanvasGroup group;
        [SerializeField] private LocalizedText nameLabel;
        [SerializeField] private TMP_Text textLabel;
        [SerializeField] private Image portrait;
        [SerializeField] private GameObject continueMarker;
        [SerializeField] private List<SpeakerView> speakers = new();
        [SerializeField, Min(1f)] private float charactersPerSecond = 40f;
        [SerializeField, Min(0f)] private float fadeDuration = 0.25f;

        private Coroutine routine;
        private Action onComplete;
        private bool typing;
        private bool skipTyping;
        private bool advance;

        public bool IsPlaying => routine != null;

        public event Action<DialogueLine> LineStarted;

        private void Awake() => SetVisible(false, true);

        public void Play(DialogueData data, Action completed) => Play(data != null ? data.lines : null, completed);

        public void Play(IReadOnlyList<DialogueLine> lines, Action completed)
        {
            Skip();
            onComplete = completed;
            if (lines == null || lines.Count == 0)
            {
                Finish();
                return;
            }

            routine = StartCoroutine(Run(lines));
        }

        public void Skip()
        {
            if (routine == null) return;
            StopCoroutine(routine);
            routine = null;
            Finish();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (typing) skipTyping = true;
            else advance = true;
        }

        private IEnumerator Run(IReadOnlyList<DialogueLine> lines)
        {
            SetVisible(true, false);
            yield return group.DOFade(1f, fadeDuration).SetLink(gameObject).WaitForCompletion();
            foreach (var line in lines)
            {
                var view = speakers.Find(s => s.speaker == line.speaker);
                LineStarted?.Invoke(line);
                ShowSpeaker(view, line.emotion);
                if (continueMarker != null) continueMarker.SetActive(false);
                typing = true;
                skipTyping = false;
                yield return Typewriter.Run(textLabel, line.Text, charactersPerSecond, view?.voiceFrequency ?? Voice.NarratorFrequency, () => skipTyping);
                typing = false;
                if (continueMarker != null) continueMarker.SetActive(true);
                advance = false;
                yield return new WaitUntil(() => advance);
                AudioManager.PlaySfx(Sfx.Tap);
            }

            yield return group.DOFade(0f, fadeDuration).SetLink(gameObject).WaitForCompletion();
            routine = null;
            Finish();
        }

        private void ShowSpeaker(SpeakerView view, Emotion emotion)
        {
            if (nameLabel != null)
            {
                if (view != null && !string.IsNullOrWhiteSpace(view.nameKey)) nameLabel.SetKey(view.nameKey);
                else nameLabel.SetRaw(string.Empty);
            }

            if (portrait == null) return;
            var sprite = view?.For(emotion);
            portrait.sprite = sprite;
            portrait.enabled = sprite != null;
        }

        private void Finish()
        {
            typing = false;
            SetVisible(false, true);
            var callback = onComplete;
            onComplete = null;
            callback?.Invoke();
        }

        private void SetVisible(bool visible, bool instant)
        {
            group.DOKill();
            if (instant) group.alpha = visible ? 1f : 0f;
            group.blocksRaycasts = visible;
            group.interactable = visible;
        }
    }
}
