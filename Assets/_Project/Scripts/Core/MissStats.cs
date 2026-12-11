using System;
using System.Collections.Generic;

namespace Obydzennik
{
    public enum ScoreCategory
    {
        None,
        Tow,
        Rhythm
    }

    public sealed class MissStats
    {
        private readonly Dictionary<string, int> hits = new();
        private readonly Dictionary<string, int> misses = new();
        private readonly Dictionary<ScoreCategory, int> categoryHits = new();
        private readonly Dictionary<ScoreCategory, int> categoryMisses = new();

        public event Action<string, bool> Registered;

        public int TotalHits { get; private set; }
        public int TotalMisses { get; private set; }
        public int Streak { get; private set; }
        public int BestStreak { get; private set; }

        public float Accuracy => TotalHits + TotalMisses == 0 ? 1f : (float)TotalHits / (TotalHits + TotalMisses);

        public void RegisterHit(string stage, ScoreCategory category = ScoreCategory.None)
        {
            Increment(hits, stage);
            Increment(categoryHits, category);
            TotalHits++;
            Streak++;
            BestStreak = Math.Max(BestStreak, Streak);
            Registered?.Invoke(stage, true);
        }

        public void RegisterMiss(string stage, ScoreCategory category = ScoreCategory.None)
        {
            Increment(misses, stage);
            Increment(categoryMisses, category);
            TotalMisses++;
            Streak = 0;
            Registered?.Invoke(stage, false);
        }

        public StageResult ResultFor(string stage) => new(Get(hits, stage), Get(misses, stage));

        public float? AccuracyFor(ScoreCategory category)
        {
            var hit = Get(categoryHits, category);
            var miss = Get(categoryMisses, category);
            return hit + miss == 0 ? null : (float)hit / (hit + miss);
        }

        public void Reset()
        {
            hits.Clear();
            misses.Clear();
            categoryHits.Clear();
            categoryMisses.Clear();
            TotalHits = 0;
            TotalMisses = 0;
            Streak = 0;
            BestStreak = 0;
        }

        private static void Increment<T>(Dictionary<T, int> map, T key) => map[key] = Get(map, key) + 1;

        private static int Get<T>(Dictionary<T, int> map, T key) => map.TryGetValue(key, out var value) ? value : 0;
    }
}
