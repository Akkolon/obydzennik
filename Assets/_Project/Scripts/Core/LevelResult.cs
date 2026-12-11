using UnityEngine;

namespace Obydzennik
{
    public readonly struct LevelResult
    {
        public LevelResult(float? towAccuracy, float? rhythmAccuracy, float seconds)
        {
            TowAccuracy = towAccuracy;
            RhythmAccuracy = rhythmAccuracy;
            Seconds = seconds;
        }

        public float? TowAccuracy { get; }
        public float? RhythmAccuracy { get; }
        public float Seconds { get; }

        public float Average
        {
            get
            {
                if (TowAccuracy.HasValue && RhythmAccuracy.HasValue) return (TowAccuracy.Value + RhythmAccuracy.Value) * 0.5f;
                return TowAccuracy ?? RhythmAccuracy ?? 1f;
            }
        }

        public static string FormatPercent(float? value) =>
            value.HasValue ? $"{Mathf.RoundToInt(value.Value * 100f)}%" : "—";

        public static string FormatTime(float seconds)
        {
            var total = Mathf.Max(0, Mathf.RoundToInt(seconds));
            return $"{total / 60}:{total % 60:00}";
        }
    }
}
