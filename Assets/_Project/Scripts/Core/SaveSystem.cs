using System;
using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    public static class SaveSystem
    {
        private const string LastCompletedKey = "last_completed";
        private const string YarnKey = "yarn";
        private const string GiftKey = "tutorial_gift";
        private const string OwnedKey = "wardrobe_owned";
        private const string EquippedPrefix = "wardrobe_equipped_";
        private const char Separator = '|';

        private static HashSet<string> owned;

        public static event Action<int> YarnChanged;

        public static int LastCompletedIndex => PlayerPrefs.GetInt(LastCompletedKey, -1);
        public static int Yarn => PlayerPrefs.GetInt(YarnKey, 0);
        public static bool TutorialGiftReceived => PlayerPrefs.GetInt(GiftKey, 0) == 1;

        public static bool IsUnlocked(int levelIndex) => levelIndex <= LastCompletedIndex + 1;
        public static bool IsCompleted(int levelIndex) => GetFlag(levelIndex, "done");
        public static bool HasTowBonus(int levelIndex) => GetFlag(levelIndex, "tow");
        public static bool HasRhythmBonus(int levelIndex) => GetFlag(levelIndex, "rhythm");
        public static float BestSeconds(int levelIndex) => PlayerPrefs.GetFloat(LevelKey(levelIndex, "time"), 0f);

        public static void RecordLevel(int levelIndex, LevelResult result, RewardBreakdown reward)
        {
            PlayerPrefs.SetInt(LastCompletedKey, Mathf.Max(LastCompletedIndex, levelIndex));
            SetFlag(levelIndex, "done");
            if (reward.Tow > 0) SetFlag(levelIndex, "tow");
            if (reward.Rhythm > 0) SetFlag(levelIndex, "rhythm");
            if (reward.Gift > 0) PlayerPrefs.SetInt(GiftKey, 1);
            var best = BestSeconds(levelIndex);
            if (best <= 0f || result.Seconds < best) PlayerPrefs.SetFloat(LevelKey(levelIndex, "time"), result.Seconds);
            AddYarn(reward.Total);
        }

        public static void AddYarn(int amount)
        {
            if (amount <= 0) return;
            SetYarn(Yarn + amount);
        }

        public static bool TrySpendYarn(int amount)
        {
            if (amount <= 0) return true;
            if (Yarn < amount) return false;
            SetYarn(Yarn - amount);
            return true;
        }

        public static bool IsOwned(string itemId) => !string.IsNullOrWhiteSpace(itemId) && Owned.Contains(itemId);

        public static void AddOwned(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId) || !Owned.Add(itemId)) return;
            PlayerPrefs.SetString(OwnedKey, string.Join(Separator, Owned));
            PlayerPrefs.Save();
        }

        public static string GetEquipped(WardrobeSlot slot) => PlayerPrefs.GetString(EquippedPrefix + slot, string.Empty);

        public static void SetEquipped(WardrobeSlot slot, string itemId)
        {
            PlayerPrefs.SetString(EquippedPrefix + slot, itemId ?? string.Empty);
            PlayerPrefs.Save();
        }

        public static void Flush() => PlayerPrefs.Save();

        public static void ResetAll()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            owned = null;
            YarnChanged?.Invoke(0);
        }

        private static HashSet<string> Owned
        {
            get
            {
                if (owned != null) return owned;
                var raw = PlayerPrefs.GetString(OwnedKey, string.Empty);
                owned = new HashSet<string>(raw.Split(Separator, StringSplitOptions.RemoveEmptyEntries));
                return owned;
            }
        }

        private static void SetYarn(int value)
        {
            PlayerPrefs.SetInt(YarnKey, Mathf.Max(0, value));
            PlayerPrefs.Save();
            YarnChanged?.Invoke(Yarn);
        }

        private static string LevelKey(int levelIndex, string field) => $"level_{levelIndex}_{field}";

        private static bool GetFlag(int levelIndex, string field) => PlayerPrefs.GetInt(LevelKey(levelIndex, field), 0) == 1;

        private static void SetFlag(int levelIndex, string field) => PlayerPrefs.SetInt(LevelKey(levelIndex, field), 1);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            owned = null;
            YarnChanged = null;
        }
    }
}
