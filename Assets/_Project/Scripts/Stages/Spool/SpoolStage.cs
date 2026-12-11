using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class SpoolStage : StageBase
    {
        [SerializeField] private TiltInput tilt;
        [SerializeField] private Transform spool;
        [SerializeField] private SpriteRenderer spoolRenderer;
        [SerializeField] private SpriteRenderer windingRenderer;
        [SerializeField] private Sprite[] windingStages;
        [SerializeField, Min(1f)] private float safeAngle = 15f;
        [SerializeField, Min(2f)] private float slipAngle = 35f;
        [SerializeField, Range(0f, 0.5f)] private float slipPenalty = 0.1f;
        [SerializeField, Min(0f)] private float driftBase = 10f;
        [SerializeField, Min(0f)] private float driftGrowth = 18f;
        [SerializeField, Min(0.01f)] private float noiseSpeed = 0.35f;
        [SerializeField, Min(0.1f)] private float recoverTime = 1.2f;
        [SerializeField, Min(0f)] private float wobbleAmplitude = 2f;
        [SerializeField, Min(0f)] private float wobbleSpeed = 9f;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color warnColor = new(1f, 0.65f, 0.3f);
        [SerializeField] private AudioSource whirLoop;
        [SerializeField] private GameObject tiltHint;
        [SerializeField] private GameObject swipeHint;
        [SerializeField] private GameObject warnMarker;
        [SerializeField, Min(0f)] private float tiltHintDuration = 2.5f;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private string tiltKey = "spool.hint.tilt";
        [SerializeField] private string swipeKey = "spool.hint.swipe";
        [SerializeField] private string keysKey = "spool.hint.keys";

        private float progress;
        private float noiseSeed;
        private float recoverStart;
        private bool running;
        private int shownStage;
        private int bestStage;

        public float Progress => progress;
        public float CurrentAngle { get; private set; }

        protected override void OnBegin()
        {
            progress = 0f;
            shownStage = -1;
            bestStage = 0;
            noiseSeed = Random.Range(0f, 1000f);
            recoverStart = Time.time;
            spool.localRotation = Quaternion.identity;
            spoolRenderer.color = normalColor;
            tilt.enabled = true;
            tilt.Calibrate();
            UpdateWinding();
            AudioManager.Route(whirLoop, AudioChannel.Sfx);
            if (whirLoop != null) whirLoop.Play();
            if (warnMarker != null) warnMarker.SetActive(false);
            var swipe = tilt.ActiveSource == TiltInput.Source.Swipe;
            Context.Mascot.Say(tilt.ActiveSource switch
            {
                TiltInput.Source.Sensor => tiltKey,
                TiltInput.Source.Swipe => swipeKey,
                _ => keysKey
            }, 3f);
            var hint = swipe ? swipeHint : tiltHint;
            if (hint != null) StartCoroutine(ShowHint(hint));
            running = true;
        }

        protected override void OnEnd()
        {
            StopAllCoroutines();
            running = false;
            tilt.enabled = false;
            if (whirLoop != null) whirLoop.Stop();
            if (tiltHint != null) tiltHint.SetActive(false);
            if (swipeHint != null) swipeHint.SetActive(false);
            if (warnMarker != null) warnMarker.SetActive(false);
        }

        private void Update()
        {
            if (!running) return;

            var calm = Mathf.Clamp01((Time.time - recoverStart) / recoverTime);
            var noise = Mathf.PerlinNoise(noiseSeed, Time.time * noiseSpeed) * 2f - 1f;
            var drift = noise * (driftBase + driftGrowth * progress) * Context.Tuning.SpoolDrift * calm;
            CurrentAngle = drift + tilt.Angle;

            var wobble = Mathf.Sin(Time.time * wobbleSpeed) * wobbleAmplitude;
            spool.localRotation = Quaternion.Euler(0f, 0f, -(CurrentAngle + wobble));

            var abs = Mathf.Abs(CurrentAngle);
            if (abs >= slipAngle && calm >= 1f)
            {
                Slip();
                return;
            }

            var safe = abs < safeAngle;
            spoolRenderer.color = safe ? normalColor : warnColor;
            if (whirLoop != null) whirLoop.volume = (safe ? 1f : 0.25f) * AudioManager.Scale(AudioChannel.Sfx);
            if (warnMarker != null) warnMarker.SetActive(!safe);
            if (!safe) return;

            progress = Mathf.Min(1f, progress + Time.deltaTime / Level.spoolDuration);
            UpdateWinding();
            if (progress >= 1f) StartCoroutine(Finish());
        }

        private void Slip()
        {
            progress = Mathf.Max(0f, progress - slipPenalty);
            recoverStart = Time.time;
            noiseSeed += 37f;
            RegisterMiss();
            AudioManager.PlaySfx(Sfx.ThreadSnap);
            Juice.Vibrate();
            Juice.Shake(0.1f, 0.2f);
            UpdateWinding();
        }

        private void UpdateWinding()
        {
            if (windingStages == null || windingStages.Length == 0) return;
            var index = Mathf.Min(windingStages.Length - 1, Mathf.FloorToInt(progress * windingStages.Length));
            if (index == shownStage) return;
            shownStage = index;
            windingRenderer.sprite = windingStages[index];
            if (index <= bestStage) return;
            bestStage = index;
            RegisterHit();
        }

        private IEnumerator ShowHint(GameObject hint)
        {
            hint.SetActive(true);
            yield return new WaitForSeconds(tiltHintDuration);
            hint.SetActive(false);
        }

        private IEnumerator Finish()
        {
            running = false;
            tilt.enabled = false;
            if (whirLoop != null) whirLoop.Stop();
            spoolRenderer.color = normalColor;
            if (warnMarker != null) warnMarker.SetActive(false);
            RegisterHit();
            AudioManager.PlaySfx(Sfx.StageComplete);
            yield return spool.DOLocalRotate(Vector3.zero, 0.3f).SetLink(gameObject).WaitForCompletion();
            if (exitPoint != null)
            {
                yield return DOTween.Sequence()
                    .SetLink(gameObject)
                    .Append(spool.DOScale(spool.localScale * 1.2f, 0.25f).SetEase(Ease.OutBack))
                    .Append(spool.DOMove(exitPoint.position, 0.5f).SetEase(Ease.InCubic))
                    .WaitForCompletion();
            }

            Complete();
        }
    }
}
