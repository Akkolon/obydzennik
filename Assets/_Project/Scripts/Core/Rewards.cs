using System;
using UnityEngine;

namespace Obydzennik
{
    [Serializable]
    public sealed class RewardRules
    {
        [Min(0)] public int completion = 20;
        [Min(0)] public int towBonus = 10;
        [Min(0)] public int rhythmBonus = 10;
        [Min(0)] public int tutorialGift = 20;
        [Range(0f, 1f)] public float bonusThreshold = 0.9f;
    }

    public readonly struct RewardBreakdown
    {
        public RewardBreakdown(int completion, int tow, int rhythm, int gift)
        {
            Completion = completion;
            Tow = tow;
            Rhythm = rhythm;
            Gift = gift;
        }

        public int Completion { get; }
        public int Tow { get; }
        public int Rhythm { get; }
        public int Gift { get; }
        public int Earned => Completion + Tow + Rhythm;
        public int Total => Earned + Gift;
    }

    public static class Rewards
    {
        public static RewardBreakdown Calculate(int levelIndex, LevelResult result, RewardRules rules)
        {
            var completion = SaveSystem.IsCompleted(levelIndex) ? 0 : rules.completion;
            var tow = result.TowAccuracy >= rules.bonusThreshold && !SaveSystem.HasTowBonus(levelIndex) ? rules.towBonus : 0;
            var rhythm = result.RhythmAccuracy >= rules.bonusThreshold && !SaveSystem.HasRhythmBonus(levelIndex) ? rules.rhythmBonus : 0;
            var gift = levelIndex == 0 && !SaveSystem.TutorialGiftReceived ? rules.tutorialGift : 0;
            return new RewardBreakdown(completion, tow, rhythm, gift);
        }

        public static RewardBreakdown Grant(int levelIndex, LevelResult result, RewardRules rules)
        {
            var reward = Calculate(levelIndex, result, rules);
            SaveSystem.RecordLevel(levelIndex, result, reward);
            return reward;
        }
    }
}
