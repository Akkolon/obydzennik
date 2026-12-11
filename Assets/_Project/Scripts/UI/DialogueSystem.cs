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
            public string displayName;
            public Sprite neutral;
            public Sprite happy;
            public Sprite worried;

            public Sprite For(Emotion emotion) => emotion switch
            {
                Emotion.Happy when happy != null => happy,
                Emotion.Worried when worried != null => worried,
                _ => neutral
            };
        }

        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private TMP_Text textLabel;
        [SerializeField] private Image portrait;
        [SerializeField] private List<SpeakerView> speakers = new();
        [SerializeField, Min(1f)] private float charactersPerSecond = 40f;
        [SerializeField, Min(1)] private int typingSoundEvery = 3;
        [SerializeField, Min(0f)] private float fadeDuration = 0.25f;

        private Coroutine routine;
        private Action onComplete;
        private bool typing;
        private bool skipTyping;
        private bool advance;

        public bool IsPlaying => routine != null;

        private void Awake() => SetVisible(false, true);

        public void Play(DialogueData data, Action completed)
        {
            Skip();
            onComplete = completed;
            if (data == null || data.lines.Count == 0)
            {
                Finish();
                return;
            }

            routine = StartCoroutine(Run(data));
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

        private IEnumerator Run(DialogueData data)
        {
            SetVisible(true, false);
            yield return group.DOFade(1f, fadeDuration).SetLink(gameObject).WaitForCompletion();
            foreach (var line in data.lines)
            {
                ShowSpeaker(line);
                yield return TypeLine(line.text);
                advance = false;
                yield return new WaitUntil(() => advance);
                AudioManager.PlaySfx(Sfx.Tap);
            }

            yield return group.DOFade(0f, fadeDuration).SetLink(gameObject).WaitForCompletion();
            routine = null;
            Finish();
        }

        private IEnumerator TypeLine(string text)
        {
            textLabel.text = text;
            textLabel.maxVisibleCharacters = 0;
            textLabel.ForceMeshUpdate();
            var total = textLabel.textInfo.characterCount;
            var shown = 0f;
            var lastSoundAt = 0;
            typing = true;
            skipTyping = false;
            while (shown < total && !skipTyping)
            {
                shown += charactersPerSecond * Time.deltaTime;
                var visible = Mathf.Min(total, Mathf.FloorToInt(shown));
                textLabel.maxVisibleCharacters = visible;
                if (visible - lastSoundAt >= typingSoundEvery)
                {
                    lastSoundAt = visible;
                    AudioManager.PlaySfx(Sfx.Typing);
                }

                yield return null;
            }

            textLabel.maxVisibleCharacters = total;
            typing = false;
        }

        private void ShowSpeaker(DialogueLine line)
        {
            var view = speakers.Find(s => s.speaker == line.speaker);
            if (nameLabel != null) nameLabel.text = view?.displayName ?? string.Empty;
            if (portrait == null) return;
            var sprite = view?.For(line.emotion);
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
