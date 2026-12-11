using System;
using System.Collections.Generic;

namespace Obydzennik
{
    public sealed class MissStats
    {
        private readonly Dictionary<string, int> hits = new();
        private readonly Dictionary<string, int> misses = new();

        public event Action<string, bool> Registered;

        public int TotalHits { get; private set; }
        public int TotalMisses { get; private set; }
        public int Streak { get; private set; }
        public int BestStreak { get; private set; }

        public float Accuracy => TotalHits + TotalMisses == 0 ? 1f : (float)TotalHits / (TotalHits + TotalMisses);

        public void RegisterHit(string stage)
        {
            Increment(hits, stage);
            TotalHits++;
            Streak++;
            BestStreak = Math.Max(BestStreak, Streak);
            Registered?.Invoke(stage, true);
        }

        public void RegisterMiss(string stage)
        {
            Increment(misses, stage);
            TotalMisses++;
            Streak = 0;
            Registered?.Invoke(stage, false);
        }

        public StageResult ResultFor(string stage) => new(Get(hits, stage), Get(misses, stage));

        public int Stars(float threeStars = 0.9f, float twoStars = 0.7f) =>
            Accuracy >= threeStars ? 3 : Accuracy >= twoStars ? 2 : 1;

        public void Reset()
        {
            hits.Clear();
            misses.Clear();
            TotalHits = 0;
            TotalMisses = 0;
            Streak = 0;
            BestStreak = 0;
        }

        private static void Increment(Dictionary<string, int> map, string key) => map[key] = Get(map, key) + 1;

        private static int Get(Dictionary<string, int> map, string key) => map.TryGetValue(key, out var value) ? value : 0;
    }
}
