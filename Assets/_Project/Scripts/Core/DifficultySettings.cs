using System;
using UnityEngine;

namespace Obydzennik
{
    public readonly struct LevelTuning
    {
        public LevelTuning(float difficulty, int goodTow, int badTow, int knots, float rhythmRate, float spoolDrift)
        {
            Difficulty = difficulty;
            GoodTowCount = goodTow;
            BadTowCount = badTow;
            KnotCount = knots;
            RhythmRate = rhythmRate;
            SpoolDrift = spoolDrift;
        }

        public float Difficulty { get; }
        public int GoodTowCount { get; }
        public int BadTowCount { get; }
        public int KnotCount { get; }
        public float RhythmRate { get; }
        public float SpoolDrift { get; }
    }

    [Serializable]
    public sealed class DifficultySettings
    {
        [Header("Пучки кудели")]
        [Min(2)] public int easyTowCount = 8;
        [Min(2)] public int hardTowCount = 14;
        [Range(0.1f, 0.9f)] public float badShare = 0.4f;

        [Header("Колтуны")]
        [Min(1)] public int easyKnots = 3;
        [Min(1)] public int hardKnots = 6;

        [Header("Темп ритма")]
        [Range(0.6f, 1f)] public float slowRate = 0.9f;
        [Range(1f, 1.5f)] public float fastRate = 1.15f;

        [Header("Покачивание цевки")]
        [Min(0f)] public float weakDrift = 0.6f;
        [Min(0f)] public float strongDrift = 1.5f;

        [Header("Волна сложности")]
        [Min(1)] public int stepsToMax = 8;

        public static int WaveStep(int levelIndex)
        {
            var index = Mathf.Max(0, levelIndex);
            return index - 2 * (index / 3);
        }

        public float Evaluate(int levelIndex) => Mathf.Clamp01(WaveStep(levelIndex) / (float)stepsToMax);

        public LevelTuning TuningFor(int levelIndex, LevelData level)
        {
            var t = level != null && level.overrideDifficulty ? level.difficulty : Evaluate(levelIndex);
            var total = Mathf.Max(2, Mathf.RoundToInt(Mathf.Lerp(easyTowCount, hardTowCount, t)));
            var bad = Mathf.Clamp(Mathf.RoundToInt(total * badShare), 1, total - 1);
            var knots = Mathf.RoundToInt(Mathf.Lerp(easyKnots, hardKnots, t));
            return new LevelTuning(t, total - bad, bad, knots, Mathf.Lerp(slowRate, fastRate, t), Mathf.Lerp(weakDrift, strongDrift, t));
        }
    }
}
