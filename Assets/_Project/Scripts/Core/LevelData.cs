using UnityEngine;

namespace Obydzennik
{
    [CreateAssetMenu(menuName = "Obydzennik/Level Data", fileName = "LevelData")]
    public sealed class LevelData : ScriptableObject
    {
        [Header("Общее")]
        public string titleKey = "village.zalesse";
        public DisasterType disaster;
        public Sprite disasterIcon;
        public Sprite villageGray;
        public Sprite villageColor;
        public DialogueData intro;
        public string[] factKeys = { "fact.one_day" };

        [Header("Уборка")]
        public Sprite hutBackground;
        public GameObject clutterLayout;

        [Header("Сложность")]
        public bool overrideDifficulty;
        [Range(0f, 1f)] public float difficulty;

        [Header("Цевка")]
        [Min(5f)] public float spoolDuration = 20f;

        [Header("Ритм")]
        public BeatMap spinningBeatMap;
        public BeatMap weavingBeatMap;

        [Header("Ткачество")]
        [Min(1)] public int rowsToWeave = 24;
        public Color[] stripePattern =
        {
            Color.white, Color.white, Color.white, Color.white,
            new(0.75f, 0.1f, 0.1f), new(0.75f, 0.1f, 0.1f)
        };

        public string Title => Loc.Get(titleKey);

        public string FactFor(int levelIndex) =>
            factKeys is { Length: > 0 } facts ? facts[Mathf.Abs(levelIndex) % facts.Length] : string.Empty;
    }
}
