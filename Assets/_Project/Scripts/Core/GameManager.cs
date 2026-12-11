using UnityEngine;
using UnityEngine.SceneManagement;

namespace Obydzennik
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private LevelCatalog catalog;
        [SerializeField] private string menuScene = "MainMenu";
        [SerializeField] private string levelScene = "Level";
        [SerializeField] private int targetFrameRate = 60;

        public static GameManager Instance { get; private set; }

        public LevelCatalog Catalog => catalog;
        public int CurrentLevelIndex { get; private set; }
        public LevelData CurrentLevel => catalog != null ? catalog.Get(CurrentLevelIndex) : null;
        public bool HasNextLevel => catalog != null && CurrentLevelIndex + 1 < catalog.Count;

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
            CurrentLevelIndex = catalog != null ? Mathf.Clamp(index, 0, Mathf.Max(0, catalog.Count - 1)) : 0;
            SceneManager.LoadScene(levelScene);
        }

        public void StartNextLevel()
        {
            if (HasNextLevel) StartLevel(CurrentLevelIndex + 1);
            else OpenMenu();
        }

        public void OpenMenu() => SceneManager.LoadScene(menuScene);

        public void ReportLevelCompleted(int stars, int coins) => SaveSystem.CompleteLevel(CurrentLevelIndex, stars, coins);
    }
}
