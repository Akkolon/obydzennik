using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class SortingStage : StageBase
    {
        public override ScoreCategory Category => ScoreCategory.Tow;

        [SerializeField] private TowBundle bundlePrefab;
        [SerializeField] private Sprite[] goodSprites;
        [SerializeField] private Sprite[] badSprites;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform stackPoint;
        [SerializeField] private Vector3 stackStep = new(0.06f, -0.1f, 0f);
        [SerializeField, Min(1)] private int visibleDepth = 3;
        [SerializeField] private int baseSortingOrder = 50;
        [SerializeField, Min(0.1f)] private float flyDuration = 0.35f;
        [SerializeField, Min(0.1f)] private float rejectDuration = 0.45f;
        [SerializeField, Range(0f, 1f)] private float minHorizontalRatio = 0.35f;
        [SerializeField] private Transform frontPoint;
        [SerializeField, Min(1f)] private float frontScale = 1.6f;
        [SerializeField] private Vector3 badRetreatOffset = new(0f, 1.2f, 0f);
        [SerializeField, Min(0.1f)] private float outroDuration = 0.6f;
        [SerializeField] private string tutorialKey = "sorting.tutorial";
        [SerializeField] private string[] wrongKeys = { "sorting.wrong.1", "sorting.wrong.2", "sorting.wrong.3" };

        private readonly List<TowBundle> stack = new();
        private bool rejecting;
        private bool tutorialActive;
        private bool finishing;
        private int flying;

        protected override void OnBegin()
        {
            rejecting = false;
            tutorialActive = false;
            finishing = false;
            flying = 0;
            if (!Context.GoodBasket.gameObject.activeSelf) Context.GoodBasket.ShowInstant();
            if (!Context.BadBasket.gameObject.activeSelf) Context.BadBasket.ShowInstant();
            BuildStack();
            InputService.Instance.Swiped += OnSwipe;
            if (Context.IsFirstLevel) StartCoroutine(Tutorial());
        }

        protected override void OnEnd()
        {
            StopAllCoroutines();
            if (InputService.HasInstance) InputService.Instance.Swiped -= OnSwipe;
            Context.Mascot.HidePointer();
            foreach (var bundle in stack)
            {
                if (bundle != null) Destroy(bundle.gameObject);
            }

            stack.Clear();
        }

        private void BuildStack()
        {
            var kinds = new List<bool>();
            for (var i = 0; i < Context.Tuning.GoodTowCount; i++) kinds.Add(true);
            for (var i = 0; i < Context.Tuning.BadTowCount; i++) kinds.Add(false);
            Shuffle(kinds);
            if (Context.IsFirstLevel) PutGoodThenBadFirst(kinds);

            foreach (var good in kinds)
            {
                var bundle = Instantiate(bundlePrefab, spawnPoint.position, Quaternion.identity, transform);
                bundle.Setup(good, Pick(good ? goodSprites : badSprites));
                stack.Add(bundle);
            }

            Layout(true);
        }

        private void Layout(bool fromSpawn)
        {
            for (var i = 0; i < stack.Count; i++)
            {
                var depth = Mathf.Min(i, visibleDepth);
                stack[i].SetOrder(baseSortingOrder + stack.Count - i);
                stack[i].MoveTo(stackPoint.position + stackStep * depth, fromSpawn ? 0.5f : 0.15f, fromSpawn ? (stack.Count - i) * 0.03f : 0f);
            }
        }

        private IEnumerator Tutorial()
        {
            tutorialActive = true;
            Context.Mascot.Say(tutorialKey, 4f);
            yield return new WaitForSeconds(0.9f);
            if (!tutorialActive || stack.Count == 0) yield break;
            var target = stack[0].IsGood ? Context.GoodBasket : Context.BadBasket;
            Context.Mascot.PointSwipe(stackPoint.position, target.MouthPosition);
        }

        private void OnSwipe(SwipeData swipe)
        {
            if (rejecting || finishing || stack.Count == 0) return;
            var delta = swipe.Delta;
            if (Mathf.Abs(delta.x) < Mathf.Abs(delta.y) * minHorizontalRatio) return;

            if (tutorialActive)
            {
                tutorialActive = false;
                Context.Mascot.HidePointer();
            }

            var good = Context.GoodBasket;
            var bad = Context.BadBasket;
            var goodIsLeft = good.transform.position.x <= bad.transform.position.x;
            var basket = (delta.x < 0f) == goodIsLeft ? good : bad;
            var top = stack[0];
            if ((basket == good) == top.IsGood) Accept(top, basket);
            else Reject(top, basket);
        }

        private void Accept(TowBundle bundle, Basket basket)
        {
            stack.RemoveAt(0);
            flying++;
            RegisterHit();
            AudioManager.PlaySfx(Sfx.TowThrow);
            bundle.FlyInto(basket.MouthPosition, flyDuration).OnComplete(() =>
            {
                basket.Bounce();
                AudioManager.PlaySfx(Sfx.TowLand);
                Destroy(bundle.gameObject);
                flying--;
                if (stack.Count == 0 && flying == 0 && IsRunning) StartCoroutine(Finish());
            });
            Layout(false);
        }

        private void Reject(TowBundle bundle, Basket basket)
        {
            rejecting = true;
            RegisterMiss();
            AudioManager.PlaySfx(Sfx.Error);
            Juice.Vibrate();
            if (wrongKeys.Length > 0) Context.Mascot.Say(wrongKeys[Random.Range(0, wrongKeys.Length)], 1.5f);
            bundle.Reject(basket.MouthPosition, stackPoint.position, rejectDuration).OnComplete(() => rejecting = false);
        }

        private IEnumerator Finish()
        {
            finishing = true;
            yield return new WaitForSeconds(0.2f);
            Context.GoodBasket.MoveToFront(frontPoint.position, frontScale, outroDuration);
            Context.BadBasket.Dissolve(badRetreatOffset, 0.7f, outroDuration);
            yield return new WaitForSeconds(outroDuration + 0.1f);
            Complete();
        }

        private static Sprite Pick(Sprite[] sprites) =>
            sprites == null || sprites.Length == 0 ? null : sprites[Random.Range(0, sprites.Length)];

        private static void Shuffle<T>(IList<T> list)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private static void PutGoodThenBadFirst(List<bool> kinds)
        {
            var good = kinds.IndexOf(true);
            if (good < 0) return;
            (kinds[0], kinds[good]) = (kinds[good], kinds[0]);
            if (kinds.Count < 2) return;
            var bad = kinds.IndexOf(false, 1);
            if (bad < 0) return;
            (kinds[1], kinds[bad]) = (kinds[bad], kinds[1]);
        }
    }
}
