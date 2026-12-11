using System;
using UnityEngine;

namespace Obydzennik
{
    [CreateAssetMenu(menuName = "Obydzennik/Beat Map", fileName = "BeatMap")]
    public sealed class BeatMap : ScriptableObject
    {
        public AudioClip clip;
        [Min(30f)] public float bpm = 100f;
        [Min(0f)] public float firstBeatOffset;
        [Min(1)] public int beatsPerBar = 4;
        [Min(0)] public int skipBars = 1;
        [Min(0f)] public float endPaddingBeats = 2f;
        public float[] easyPattern = { 0f, 2f };
        public float[] normalPattern = { 0f, 1f, 2f, 3f };
        public float[] densePattern = { 0f, 1f, 1.5f, 2f, 3f, 3.5f };

        public double SecondsPerBeat => 60d / bpm;

        public double BeatToTime(double beat) => firstBeatOffset + beat * SecondsPerBeat;

        public int TotalBars => clip == null
            ? 0
            : Math.Max(0, (int)Math.Floor((clip.length - firstBeatOffset) / (SecondsPerBeat * beatsPerBar)));

        public float[] PatternFor(RhythmDifficulty difficulty) => difficulty switch
        {
            RhythmDifficulty.Easy => easyPattern,
            RhythmDifficulty.Dense => densePattern,
            _ => normalPattern
        };
    }
}
