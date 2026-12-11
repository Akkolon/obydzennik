using UnityEngine;
using UnityEngine.SceneManagement;

namespace Obydzennik
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private LevelCatalog catalog;
        [SerializeField] private RewardRules rewards = new();
        [SerializeField] private string menuScene = "MainMenu";
        [SerializeField] private string levelScene = "Level";
        [SerializeField] private int targetFrameRate = 60;

        public static GameManager Instance { get; private set; }

        public LevelCatalog Catalog => catalog;
        public RewardRules Rewards => rewards;
        public int CurrentLevelIndex { get; private set; }
        public LevelData CurrentLevel => catalog != null ? catalog.Get(CurrentLevelIndex) : null;
        public LevelTuning CurrentTuning => catalog != null ? catalog.TuningFor(CurrentLevelIndex) : new DifficultySettings().TuningFor(CurrentLevelIndex, null);
        public int LevelCount => catalog != null ? catalog.Count : 0;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = targetFrameRate;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        public void StartLevel(int index)
        {
            CurrentLevelIndex = Mathf.Clamp(index, 0, Mathf.Max(0, LevelCount - 1));
            GamePause.Set(false);
            SceneManager.LoadScene(levelScene);
        }

        public void RestartLevel() => StartLevel(CurrentLevelIndex);

        public void OpenMenu()
        {
            GamePause.Set(false);
            SceneManager.LoadScene(menuScene);
        }

        public RewardBreakdown CompleteLevel(LevelResult result) =>
            Obydzennik.Rewards.Grant(CurrentLevelIndex, result, rewards);

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveSystem.Flush();
        }
    }
}
