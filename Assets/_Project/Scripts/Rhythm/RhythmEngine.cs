using System;
using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class RhythmEngine : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float perfectWindow = 0.06f;
        [SerializeField, Min(0.02f)] private float goodWindow = 0.12f;
        [SerializeField, Min(0.05f)] private float earlyMissWindow = 0.3f;
        [SerializeField, Min(0.3f)] private float approachTime = 1.2f;
        [SerializeField, Min(0.1f)] private float scheduleDelay = 1f;
        [SerializeField] private bool dynamicDifficulty = true;
        [SerializeField] private RhythmDifficulty startDifficulty = RhythmDifficulty.Normal;
        [SerializeField] private bool penalizeEmptyTaps;
        [SerializeField] private DifficultyDirector difficulty = new();

        private readonly List<RhythmNote> upcoming = new();
        private readonly List<RhythmNote> pending = new();
        private readonly float[][] patterns = new float[3][];
        private AudioSource source;
        private BeatMap map;
        private double dspStart;
        private double offset;
        private double songEnd;
        private int nextBar;
        private int totalBars;
        private int noteCounter;

        public event Action<RhythmNote> NoteSpawned;
        public event Action<RhythmNote, Judgement, double> NoteJudged;
        public event Action EmptyTap;
        public event Action Finished;

        public DifficultyDirector Difficulty => difficulty;
        public bool IsPlaying { get; private set; }
        public float ApproachTime => approachTime;
        public double SongTime => IsPlaying ? AudioSettings.dspTime - dspStart - offset : 0d;
        public double LastOffset { get; private set; }
        public BeatMap Map => map;
        public IReadOnlyList<RhythmNote> Pending => pending;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
        }

        private void OnDisable() => Stop();

        public void Play(BeatMap beatMap)
        {
            Stop();
            if (beatMap == null || beatMap.clip == null)
            {
                Debug.LogError("RhythmEngine: BeatMap или его AudioClip не назначен.");
                return;
            }

            map = beatMap;
            patterns[(int)RhythmDifficulty.Easy] = Sorted(map.easyPattern);
            patterns[(int)RhythmDifficulty.Normal] = Sorted(map.normalPattern);
            patterns[(int)RhythmDifficulty.Dense] = Sorted(map.densePattern);
            upcoming.Clear();
            pending.Clear();
            noteCounter = 0;
            nextBar = map.skipBars;
            totalBars = map.TotalBars;
            songEnd = map.clip.length;
            RefreshCalibration();
            difficulty.Reset(startDifficulty);

            source.clip = map.clip;
            dspStart = AudioSettings.dspTime + scheduleDelay;
            source.PlayScheduled(dspStart);
            IsPlaying = true;
            InputService.Instance.AnyFingerDown += OnPress;
        }

        public void Stop()
        {
            if (!IsPlaying) return;
            IsPlaying = false;
            if (source != null) source.Stop();
            if (InputService.HasInstance) InputService.Instance.AnyFingerDown -= OnPress;
            upcoming.Clear();
            pending.Clear();
        }

        public void RefreshCalibration() => offset = RhythmCalibration.OffsetSeconds;

        public double TimeUntil(RhythmNote note) => note.Time - SongTime;

        private void Update()
        {
            if (!IsPlaying) return;
            var time = SongTime;
            Generate(time);
            Spawn(time);
            ExpireMisses(time);
            if (time < songEnd || upcoming.Count > 0 || pending.Count > 0) return;
            Stop();
            Finished?.Invoke();
        }

        private void Generate(double time)
        {
            var barLength = map.SecondsPerBeat * map.beatsPerBar;
            var lastNoteTime = songEnd - map.endPaddingBeats * map.SecondsPerBeat;
            while (nextBar < totalBars && map.BeatToTime(nextBar * map.beatsPerBar) <= time + approachTime + barLength)
            {
                foreach (var beat in patterns[(int)difficulty.Current])
                {
                    var noteTime = map.BeatToTime(nextBar * map.beatsPerBar + beat);
                    if (noteTime <= lastNoteTime) upcoming.Add(new RhythmNote(noteCounter++, noteTime));
                }

                nextBar++;
            }
        }

        private void Spawn(double time)
        {
            while (upcoming.Count > 0 && upcoming[0].Time - approachTime <= time)
            {
                var note = upcoming[0];
                upcoming.RemoveAt(0);
                pending.Add(note);
                NoteSpawned?.Invoke(note);
            }
        }

        private void ExpireMisses(double time)
        {
            while (pending.Count > 0 && time - pending[0].Time > goodWindow)
            {
                Judge(pending[0], Judgement.Miss, time - pending[0].Time);
            }
        }

        private void OnPress(Vector2 screen)
        {
            if (!IsPlaying) return;
            if (pending.Count == 0)
            {
                if (penalizeEmptyTaps) EmptyTap?.Invoke();
                return;
            }

            var note = pending[0];
            var delta = SongTime - note.Time;
            var abs = Math.Abs(delta);
            if (abs <= perfectWindow) Judge(note, Judgement.Perfect, delta);
            else if (abs <= goodWindow) Judge(note, Judgement.Good, delta);
            else if (delta < 0d && -delta <= earlyMissWindow) Judge(note, Judgement.Miss, delta);
            else if (penalizeEmptyTaps) EmptyTap?.Invoke();
        }

        private void Judge(RhythmNote note, Judgement judgement, double delta)
        {
            note.Judged = true;
            note.Result = judgement;
            pending.Remove(note);
            LastOffset = delta;
            if (dynamicDifficulty)
            {
                if (judgement == Judgement.Miss) difficulty.RegisterMiss();
                else difficulty.RegisterHit();
            }

            NoteJudged?.Invoke(note, judgement, delta);
        }

        private float[] Sorted(float[] beats)
        {
            var result = new List<float>();
            if (beats != null)
            {
                foreach (var beat in beats)
                {
                    if (beat >= 0f && beat < map.beatsPerBar) result.Add(beat);
                }
            }

            result.Sort();
            return result.ToArray();
        }
    }
}
