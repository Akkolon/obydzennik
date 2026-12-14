using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Obydzennik
{
    public sealed class StageController : MonoBehaviour
    {
        [SerializeField] private LevelData fallbackLevel;
        [SerializeField, Min(0)] private int previewLevelIndex;
        [SerializeField] private DifficultySettings fallbackDifficulty = new();
        [SerializeField] private List<StageBase> stages = new();
        [SerializeField] private Basket goodBasket;
        [SerializeField] private Basket badBasket;
        [SerializeField] private MascotHints mascot;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Transform hutRoot;
        [SerializeField] private SpriteRenderer background;
        [SerializeField] private BackdropTransition transition;
        [SerializeField] private TowelProgress towel;
        [SerializeField] private PauseMenu pauseMenu;
        [SerializeField] private ResultsScreen results;
        [SerializeField, Min(0)] private int startStageIndex;
        [SerializeField] private bool tutorialWithoutGameManager = true;

        private readonly MissStats stats = new();
        private StageContext context;
        private LevelData level;
        private int current = -1;
        private float elapsed;
        private bool finished;

        public MissStats Stats => stats;
        public float Elapsed => elapsed;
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

            var index = manager != null ? manager.CurrentLevelIndex : previewLevelIndex;
            context = new StageContext
            {
                GoodBasket = goodBasket,
                BadBasket = badBasket,
                Mascot = mascot,
                Stats = stats,
                Camera = worldCamera != null ? worldCamera : Camera.main,
                HutRoot = hutRoot,
                Background = background,
                LevelIndex = index,
                Tuning = manager != null ? manager.CurrentTuning : fallbackDifficulty.TuningFor(index, level),
                IsFirstLevel = manager != null ? index == 0 : tutorialWithoutGameManager
            };

            Debug.Log($"[Level] #{index + 1}, сложность {context.Tuning.Difficulty:0.00}, кудель {context.Tuning.GoodTowCount}+{context.Tuning.BadTowCount}, " +
                      $"колтунов {context.Tuning.KnotCount}, темп x{context.Tuning.RhythmRate:0.00}, крен x{context.Tuning.SpoolDrift:0.00}");

            if (background != null && level.hutBackground != null) background.sprite = level.hutBackground;
            foreach (var stage in stages) stage.gameObject.SetActive(false);

            if (towel != null) towel.ResetProgress();
            var startAt = Mathf.Min(startStageIndex, stages.Count);
            for (var i = 0; i < startAt; i++)
            {
                if (towel != null && stages[i].RevealsTowelPiece) towel.Reveal(true);
            }

            current = startAt - 1;
            if (startAt > 0)
            {
                goodBasket.ShowInstant();
                badBasket.ShowInstant();
            }

            if (pauseMenu != null) pauseMenu.Allowed = true;
            Next();
        }

        private void Update()
        {
            var stage = CurrentStage;
            if (!finished && stage != null && stage.IsRunning && stage.CountsTime) elapsed += Time.deltaTime;

            if (!Debug.isDebugBuild || stage == null) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.nKey.wasPressedThisFrame) stage.DebugSkip();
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
            if (transition != null && stage.TryGetComponent<StageBackdrop>(out var backdrop))
                StartCoroutine(BeginAfterTransition(stage, backdrop.Sprite));
            else
                BeginStage(stage);
        }

        private System.Collections.IEnumerator BeginAfterTransition(StageBase stage, Sprite sprite)
        {
            yield return transition.Play(sprite);
            BeginStage(stage);
        }

        private void BeginStage(StageBase stage)
        {
            stage.Completed += OnStageCompleted;
            stage.Begin(level, context);
        }

        private void OnStageCompleted(StageBase stage, StageResult result)
        {
            stage.Completed -= OnStageCompleted;
            Debug.Log($"[Stage] {stage.StageId} завершён: попаданий {result.Hits}, промахов {result.Misses}");
            if (towel != null && stage.RevealsTowelPiece) towel.Reveal(false);
            Next();
        }

        private void Finish()
        {
            finished = true;
            if (pauseMenu != null) pauseMenu.Allowed = false;
            var result = new LevelResult(stats.AccuracyFor(ScoreCategory.Tow), stats.AccuracyFor(ScoreCategory.Rhythm), elapsed);
            var manager = GameManager.Instance;
            var reward = manager != null
                ? manager.CompleteLevel(result)
                : Rewards.Calculate(context.LevelIndex, result, new RewardRules());
            if (results != null) results.Show(result, reward);
        }
    }
}
