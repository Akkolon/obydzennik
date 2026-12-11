using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Obydzennik
{
    public sealed class CleaningStage : StageBase
    {
        [SerializeField] private TMP_Text counterLabel;
        [SerializeField] private AudioClip music;
        [SerializeField, Min(0f)] private float basketDropDelay = 0.2f;
        [SerializeField, Min(0f)] private float finishPause = 0.4f;
        [SerializeField] private string startLine = "Сначала приберёмся в хате.";
        [SerializeField] private string tutorialLine = "Давай помогу! Мебель можно двигать.";

        private readonly List<Clutter> clutter = new();
        private readonly List<Movable> movables = new();
        private readonly Dictionary<Clutter, Movable> coveredBy = new();
        private GameObject layout;
        private int removed;
        private Clutter tutorialTarget;
        private bool inputLocked;
        private bool finishing;

        protected override void OnBegin()
        {
            clutter.Clear();
            movables.Clear();
            coveredBy.Clear();
            removed = 0;
            tutorialTarget = null;
            inputLocked = false;
            finishing = false;

            if (Level.clutterLayout != null)
            {
                layout = Instantiate(Level.clutterLayout, Context.HutRoot);
                clutter.AddRange(layout.GetComponentsInChildren<Clutter>());
                movables.AddRange(layout.GetComponentsInChildren<Movable>());
            }
            else
            {
                Debug.LogWarning("CleaningStage: в LevelData не задан clutterLayout.");
            }

            foreach (var movable in movables)
            {
                foreach (var item in movable.Hidden)
                {
                    if (item != null) coveredBy[item] = movable;
                }
            }

            if (counterLabel != null) counterLabel.gameObject.SetActive(true);
            UpdateCounter();
            AudioManager.PlayMusic(music);

            if (clutter.Count == 0)
            {
                StartCoroutine(Finish());
                return;
            }

            InputService.Instance.Tapped += OnTap;
            Context.Mascot.WatchIdle(NextHintTarget);
            if (Context.IsFirstLevel && movables.Any(m => m.Hidden.Count > 0)) StartCoroutine(Tutorial());
            else Context.Mascot.Say(startLine);
        }

        protected override void OnEnd()
        {
            StopAllCoroutines();
            if (InputService.HasInstance) InputService.Instance.Tapped -= OnTap;
            Context.Mascot.StopIdleWatch();
            Context.Mascot.HidePointer();
            if (counterLabel != null) counterLabel.gameObject.SetActive(false);
        }

        private IEnumerator Tutorial()
        {
            inputLocked = true;
            var movable = movables.First(m => m.Hidden.Count > 0);
            Context.Mascot.Say(tutorialLine, 3f);
            yield return new WaitForSeconds(0.8f);
            movable.Shift();
            yield return new WaitForSeconds(movable.Duration + 0.1f);
            tutorialTarget = movable.Hidden.FirstOrDefault(c => c != null && !c.IsRemoved);
            if (tutorialTarget != null) Context.Mascot.PointAt(tutorialTarget.transform.position);
            inputLocked = false;
        }

        private void OnTap(Vector2 screen)
        {
            if (inputLocked || finishing || !WorldPicker.TryPickTop(screen, out var hit)) return;

            var item = hit.GetComponentInParent<Clutter>();
            if (item != null && !item.IsRemoved)
            {
                if (tutorialTarget == null || item == tutorialTarget) Remove(item);
                return;
            }

            if (tutorialTarget != null) return;
            var movable = hit.GetComponentInParent<Movable>();
            if (movable != null) movable.Shift();
        }

        private void Remove(Clutter item)
        {
            Context.Mascot.StopPulse();
            item.Remove();
            removed++;
            UpdateCounter();
            if (item == tutorialTarget)
            {
                tutorialTarget = null;
                Context.Mascot.HidePointer();
            }

            if (removed >= clutter.Count) StartCoroutine(Finish());
        }

        private Transform NextHintTarget()
        {
            var item = clutter.FirstOrDefault(c => !c.IsRemoved);
            if (item == null) return null;
            return coveredBy.TryGetValue(item, out var movable) && !movable.Shifted ? movable.transform : item.transform;
        }

        private IEnumerator Finish()
        {
            finishing = true;
            if (InputService.HasInstance) InputService.Instance.Tapped -= OnTap;
            Context.Mascot.StopIdleWatch();
            yield return new WaitForSeconds(finishPause);
            Context.GoodBasket.Drop(0f);
            yield return Context.BadBasket.Drop(basketDropDelay).WaitForCompletion();
            AudioManager.PlaySfx(Sfx.StageComplete);
            yield return new WaitForSeconds(0.3f);
            Complete(StageResult.Empty);
        }

        private void UpdateCounter()
        {
            if (counterLabel != null) counterLabel.text = $"{removed}/{clutter.Count}";
        }
    }
}
