using System;
using UnityEngine;

namespace Obydzennik
{
    [Serializable]
    public sealed class DifficultyDirector
    {
        [SerializeField, Min(1)] private int hitsToHarder = 8;
        [SerializeField, Min(1)] private int hitsToRecover = 4;
        [SerializeField, Min(1)] private int missesToEasier = 3;

        private int hitStreak;
        private int missStreak;

        public event Action<RhythmDifficulty> Changed;

        public RhythmDifficulty Current { get; private set; } = RhythmDifficulty.Normal;

        public void Reset(RhythmDifficulty start)
        {
            Current = start;
            hitStreak = 0;
            missStreak = 0;
        }

        public void RegisterHit()
        {
            hitStreak++;
            missStreak = 0;
            var target = Current switch
            {
                RhythmDifficulty.Easy when hitStreak >= hitsToRecover => RhythmDifficulty.Normal,
                RhythmDifficulty.Normal when hitStreak >= hitsToHarder => RhythmDifficulty.Dense,
                _ => Current
            };
            Set(target);
        }

        public void RegisterMiss()
        {
            missStreak++;
            hitStreak = 0;
            if (missStreak < missesToEasier) return;
            Set(Current == RhythmDifficulty.Dense ? RhythmDifficulty.Normal : RhythmDifficulty.Easy);
            missStreak = 0;
        }

        private void Set(RhythmDifficulty value)
        {
            if (value == Current) return;
            Current = value;
            hitStreak = 0;
            missStreak = 0;
            Changed?.Invoke(value);
        }
    }
}
