using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class CombingStage : StageBase
    {
        [SerializeField] private Transform towRoot;
        [SerializeField] private SpriteRenderer towRenderer;
        [SerializeField] private Sprite tangledSprite;
        [SerializeField] private Sprite smoothSprite;
        [SerializeField] private Transform comb;
        [SerializeField, Min(0.1f)] private float combHalfWidth = 1.2f;
        [SerializeField] private float combMinY = -4f;
        [SerializeField] private float combMaxY = 4f;
        [SerializeField] private Knot knotPrefab;
        [SerializeField] private Transform[] knotSlots;
        [SerializeField, Min(0.05f)] private float knotRadius = 0.45f;
        [SerializeField, Min(1f)] private float maxCombSpeed = 14f;
        [SerializeField, Min(0.1f)] private float stuckDuration = 0.4f;
        [SerializeField] private bool hideBasketOnBegin = true;
        [SerializeField] private Transform exitPoint;
        [SerializeField, Min(0.1f)] private float exitDuration = 0.7f;
        [SerializeField] private SpriteRenderer thread;
        [SerializeField, Min(0.1f)] private float threadLength = 6f;
        [SerializeField, Min(0.1f)] private float threadGrowDuration = 0.8f;
        [SerializeField] private AudioSource rustleLoop;
        [SerializeField] private string hintKey = "combing.hint";
        [SerializeField] private string orderKey = "combing.order";
        [SerializeField] private bool orderFromTips = true;
        [SerializeField, Min(0.1f)] private float orderHintInterval = 4f;

        private readonly List<Knot> knots = new();
        private Vector3 towStart;
        private Vector3 fingerTarget;
        private bool startCaptured;
        private bool dragging;
        private bool finished;
        private bool skipNextCheck;
        private float stuckUntil;
        private float nextOrderHint;

        protected override void OnBegin()
        {
            if (!startCaptured)
            {
                towStart = towRoot.position;
                startCaptured = true;
            }

            towRoot.position = towStart;
            finished = false;
            dragging = false;
            stuckUntil = 0f;
            nextOrderHint = 0f;
            towRenderer.sprite = tangledSprite;
            comb.gameObject.SetActive(false);
            thread.drawMode = SpriteDrawMode.Tiled;
            thread.gameObject.SetActive(false);
            SpawnKnots();

            if (hideBasketOnBegin && Context.GoodBasket.gameObject.activeSelf) Context.GoodBasket.Dissolve(Vector3.zero, 1f, 0.4f);

            var input = InputService.Instance;
            input.PointerDown += OnDown;
            input.PointerMoved += OnMove;
            input.PointerUp += OnUp;
            AudioManager.Route(rustleLoop, AudioChannel.Sfx);
            Context.Mascot.Say(hintKey);
        }

        protected override void OnEnd()
        {
            StopAllCoroutines();
            Unsubscribe();
            if (rustleLoop != null) rustleLoop.Stop();
        }

        private void SpawnKnots()
        {
            foreach (var knot in knots)
            {
                if (knot != null) Destroy(knot.gameObject);
            }

            knots.Clear();
            var count = Mathf.Min(Context.Tuning.KnotCount, knotSlots.Length);
            foreach (var slot in knotSlots.OrderBy(_ => Random.value).Take(count))
            {
                var knot = Instantiate(knotPrefab, slot.position, Quaternion.identity, towRenderer.transform);
                knot.Setup();
                knots.Add(knot);
            }

            if (knots.Count == 0) Debug.LogWarning("CombingStage: нет слотов для колтунов (knotSlots).");
            RefreshReady();
        }

        private void OnDown(Vector2 screen)
        {
            if (finished) return;
            dragging = true;
            fingerTarget = ClampToTow(WorldPicker.ToWorld(screen));
            comb.position = fingerTarget;
            comb.gameObject.SetActive(true);
            if (rustleLoop == null) return;
            rustleLoop.volume = 0f;
            rustleLoop.Play();
        }

        private void OnMove(Vector2 screen) => fingerTarget = ClampToTow(WorldPicker.ToWorld(screen));

        private void OnUp(Vector2 screen)
        {
            dragging = false;
            if (rustleLoop != null) rustleLoop.Stop();
        }

        private void Update()
        {
            if (!IsRunning || !dragging || finished || Time.time < stuckUntil) return;

            var from = comb.position;
            var to = fingerTarget;
            var delta = to - from;
            var speed = delta.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
            comb.position = to;
            if (rustleLoop != null) rustleLoop.volume = Mathf.Clamp01(speed / maxCombSpeed) * AudioManager.Scale(AudioChannel.Sfx);

            if (skipNextCheck)
            {
                skipNextCheck = false;
                return;
            }

            if (delta.y >= -0.001f) return;

            var touched = knots
                .Where(k => k.CanBeHit && DistanceToSegment(k.transform.position, from, to) <= knotRadius)
                .OrderByDescending(k => k.transform.position.y)
                .FirstOrDefault();
            if (touched == null) return;

            if (orderFromTips && touched != LowestKnot())
            {
                Block(touched);
                return;
            }

            if (speed > maxCombSpeed)
            {
                Stick(touched);
                return;
            }

            touched.CombOnce();
            RegisterHit();
            RefreshReady();
            if (knots.TrueForAll(k => k.IsUntied)) StartCoroutine(Finish());
        }

        private Knot LowestKnot() =>
            knots.Where(k => !k.IsUntied).OrderBy(k => k.transform.position.y).FirstOrDefault();

        private void RefreshReady()
        {
            var lowest = orderFromTips ? LowestKnot() : null;
            foreach (var knot in knots) knot.SetReady(!orderFromTips || knot == lowest);
        }

        private void Block(Knot knot)
        {
            stuckUntil = Time.time + 0.25f;
            skipNextCheck = true;
            comb.position = new Vector3(comb.position.x, knot.transform.position.y + knotRadius, comb.position.z);
            AudioManager.PlaySfx(Sfx.CombStuck);
            if (Time.time < nextOrderHint) return;
            nextOrderHint = Time.time + orderHintInterval;
            Context.Mascot.Say(orderKey, 2f);
        }

        private void Stick(Knot knot)
        {
            stuckUntil = Time.time + stuckDuration;
            skipNextCheck = true;
            knot.Cooldown(stuckDuration + 0.1f);
            comb.position = new Vector3(comb.position.x, knot.transform.position.y, comb.position.z);
            comb.DOShakePosition(stuckDuration, 0.12f, 30).SetLink(comb.gameObject);
            RegisterMiss();
            AudioManager.PlaySfx(Sfx.CombStuck);
            Juice.Vibrate();
        }

        private IEnumerator Finish()
        {
            finished = true;
            dragging = false;
            Unsubscribe();
            if (rustleLoop != null) rustleLoop.Stop();
            comb.gameObject.SetActive(false);
            towRenderer.sprite = smoothSprite;
            towRenderer.transform.DOPunchScale(Vector3.one * 0.08f, 0.3f, 6, 0.5f).SetLink(gameObject);
            AudioManager.PlaySfx(Sfx.StageComplete);
            yield return new WaitForSeconds(0.5f);
            yield return towRoot.DOMove(exitPoint.position, exitDuration).SetEase(Ease.InOutCubic).SetLink(gameObject).WaitForCompletion();

            thread.gameObject.SetActive(true);
            SetThreadLength(0f);
            AudioManager.PlaySfx(Sfx.ThreadPull);
            yield return DOTween.To(() => thread.size.y, SetThreadLength, threadLength, threadGrowDuration)
                .SetEase(Ease.OutQuad)
                .SetLink(gameObject)
                .WaitForCompletion();
            Complete();
        }

        private void SetThreadLength(float length) => thread.size = new Vector2(thread.size.x, length);

        private Vector3 ClampToTow(Vector3 world)
        {
            var local = towRoot.InverseTransformPoint(world);
            local.x = Mathf.Clamp(local.x, -combHalfWidth, combHalfWidth);
            local.y = Mathf.Clamp(local.y, combMinY, combMaxY);
            local.z = 0f;
            return towRoot.TransformPoint(local);
        }

        private void Unsubscribe()
        {
            if (!InputService.HasInstance) return;
            var input = InputService.Instance;
            input.PointerDown -= OnDown;
            input.PointerMoved -= OnMove;
            input.PointerUp -= OnUp;
        }

        private static float DistanceToSegment(Vector3 point, Vector3 a, Vector3 b)
        {
            var ab = (Vector2)(b - a);
            var lengthSquared = ab.sqrMagnitude;
            if (lengthSquared < 0.000001f) return Vector2.Distance(point, a);
            var t = Mathf.Clamp01(Vector2.Dot((Vector2)(point - a), ab) / lengthSquared);
            return Vector2.Distance(point, (Vector2)a + ab * t);
        }
    }
}
