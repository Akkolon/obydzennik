using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Obydzennik
{
    public sealed class StageController : MonoBehaviour
    {
        [SerializeField] private LevelData fallbackLevel;
        [SerializeField] private List<StageBase> stages = new();
        [SerializeField] private Basket goodBasket;
        [SerializeField] private Basket badBasket;
        [SerializeField] private MascotHints mascot;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Transform hutRoot;
        [SerializeField] private SpriteRenderer background;
        [SerializeField] private ResultsScreen results;
        [SerializeField, Min(0)] private int startStageIndex;
        [SerializeField] private bool tutorialWithoutGameManager = true;

        private readonly MissStats stats = new();
        private StageContext context;
        private LevelData level;
        private int current = -1;

        public MissStats Stats => stats;
        public StageBase CurrentStage => current >= 0 && current < stages.Count ? stages[current] : null;

        private void Start()
        {
            var manager = GameManager.Instance;
            level = manager != null && manager.CurrentLevel != null ? manager.CurrentLevel : fallbackLevel;
            if (level == null)
            {
                Debug.LogError("StageController: нет LevelData. Укажи fallbackLevel или запусти игру со сцены Boot.");
                return;
            }

            context = new StageContext
            {
                GoodBasket = goodBasket,
                BadBasket = badBasket,
                Mascot = mascot,
                Stats = stats,
                Camera = worldCamera != null ? worldCamera : Camera.main,
                HutRoot = hutRoot,
                Background = background,
                IsFirstLevel = manager != null ? manager.CurrentLevelIndex == 0 : tutorialWithoutGameManager
            };

            if (background != null && level.hutBackground != null) background.sprite = level.hutBackground;
            foreach (var stage in stages) stage.gameObject.SetActive(false);

            current = Mathf.Min(startStageIndex, stages.Count) - 1;
            if (startStageIndex > 0)
            {
                goodBasket.ShowInstant();
                badBasket.ShowInstant();
            }

            Next();
        }

        private void Update()
        {
            if (!Debug.isDebugBuild) return;
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.nKey.wasPressedThisFrame) return;
            var stage = CurrentStage;
            if (stage != null) stage.DebugSkip();
        }

        private void Next()
        {
            current++;
            if (current >= stages.Count)
            {
                Finish();
                return;
            }

            var stage = stages[current];
            stage.Completed += OnStageCompleted;
            stage.Begin(level, context);
        }

        private void OnStageCompleted(StageBase stage, StageResult result)
        {
            stage.Completed -= OnStageCompleted;
            Debug.Log($"[Stage] {stage.StageId} завершён: попаданий {result.Hits}, промахов {result.Misses}");
            Next();
        }

        private void Finish()
        {
            var stars = stats.Stars();
            var coins = stars * level.coinsPerStar;
            var manager = GameManager.Instance;
            if (manager != null) manager.ReportLevelCompleted(stars, coins);
            if (results != null) results.Show(stars, coins, manager != null && manager.HasNextLevel, level.villageColor);
        }
    }
}
