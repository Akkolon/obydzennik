using UnityEngine;

namespace Obydzennik
{
    public static class SaveSystem
    {
        private const string LastCompletedKey = "last_completed";
        private const string CoinsKey = "coins";
        private const string StarsPrefix = "stars_";

        public static int LastCompletedIndex => PlayerPrefs.GetInt(LastCompletedKey, -1);
        public static int Coins => PlayerPrefs.GetInt(CoinsKey, 0);

        public static int GetStars(int levelIndex) => PlayerPrefs.GetInt(StarsPrefix + levelIndex, 0);

        public static bool IsUnlocked(int levelIndex) => levelIndex <= LastCompletedIndex + 1;

        public static void CompleteLevel(int levelIndex, int stars, int coinsReward)
        {
            PlayerPrefs.SetInt(LastCompletedKey, Mathf.Max(LastCompletedIndex, levelIndex));
            PlayerPrefs.SetInt(StarsPrefix + levelIndex, Mathf.Max(GetStars(levelIndex), stars));
            PlayerPrefs.SetInt(CoinsKey, Coins + Mathf.Max(0, coinsReward));
            PlayerPrefs.Save();
        }

        public static void ResetAll()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}
